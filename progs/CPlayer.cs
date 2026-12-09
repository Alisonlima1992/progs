namespace EnemyEditor
{
    public class CPlayer
    {
        public BigNumber Gold { get; private set; }
        public BigNumber Damage { get; private set; }
        public BigNumber UpgradeCost { get; private set; }
        public BigNumber UpgradeModifier { get; private set; }
        public int UpgradeLevel { get; private set; }

        public CPlayer()
        {
            Gold = new BigNumber("0");
            Damage = new BigNumber("1");
            UpgradeCost = new BigNumber("100");
            UpgradeModifier = new BigNumber("1.2");
            UpgradeLevel = 1;
        }

        public void AddGold(BigNumber amount)
        {
            Gold = Gold + amount;
        }

        public bool TryUpgrade()
        {
            if (Gold < UpgradeCost)
                return false;

            Gold = Gold - UpgradeCost;
            Damage = Damage * new BigNumber("2");
            UpgradeLevel++;

            BigNumber step = UpgradeCost * new BigNumber(UpgradeModifier.ToString());
            BigNumber factor = new BigNumber(UpgradeLevel.ToString());
            UpgradeCost = step * factor;

            return true;
        }
    }
}