using System;
using System.Collections.Generic;
using System.Linq;

namespace EnemyEditor
{
    public class CGame
    {
        private readonly List<CEnemyTemplate> templates;
        private readonly Random random = new Random();

        public CPlayer Player { get; private set; }
        public CEnemyTemplate CurrentEnemy { get; private set; }
        public BigNumber EnemyHealth { get; private set; }
        public BigNumber EnemyGold { get; private set; }

        public CGame(List<CEnemyTemplate> templates)
        {
            this.templates = templates ?? new List<CEnemyTemplate>();
            Player = new CPlayer();

            if (this.templates.Count > 0)
                SpawnNext();
        }

        public void SpawnNext()
        {
            if (templates.Count == 0)
            {
                CurrentEnemy = null;
                EnemyHealth = new BigNumber();
                EnemyGold = new BigNumber();
                return;
            }

            double sum = templates.Sum(t => t.SpawnChance);
            if (sum <= 0)
            {
                CurrentEnemy = templates[0];
            }
            else
            {
                double roll = random.NextDouble() * sum;
                double accumulated = 0;
                CurrentEnemy = templates[templates.Count - 1];

                foreach (var t in templates)
                {
                    accumulated += t.SpawnChance;
                    if (roll <= accumulated)
                    {
                        CurrentEnemy = t;
                        break;
                    }
                }
            }

            double scale = Math.Pow(1.5, Player.UpgradeLevel - 1);
            EnemyHealth = new BigNumber(CurrentEnemy.BaseLife.ToString()) *
                          new BigNumber(CurrentEnemy.LifeModifier.ToString()) *
                          new BigNumber(scale.ToString("F6"));
            EnemyGold = new BigNumber(CurrentEnemy.BaseGold.ToString()) *
                        new BigNumber(CurrentEnemy.GoldModifier.ToString()) *
                        new BigNumber(scale.ToString("F6"));
        }

        public void Hit()
        {
            if (CurrentEnemy == null || EnemyHealth.IsZero)
                return;

            if (Player.Damage >= EnemyHealth)
            {
                Player.AddGold(EnemyGold);
                SpawnNext();
            }
            else
            {
                EnemyHealth = EnemyHealth - Player.Damage;
            }
        }

        public bool TryUpgrade()
        {
            return Player.TryUpgrade();
        }
    }
}