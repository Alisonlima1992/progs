using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace EnemyEditor
{
    public partial class GameWindow : Window
    {
        private readonly CGame game;
        private readonly List<progs.EnemyIcon> icons;

        public GameWindow(CEnemyTemplateList templates, List<progs.EnemyIcon> icons)
        {
            InitializeComponent();
            this.icons = icons ?? new List<progs.EnemyIcon>();
            game = new CGame(templates.GetEnemies());
            UpdateUI();
        }

        private void UpdateUI()
        {
            GoldText.Text = game.Player.Gold.ToString();
            DamageText.Text = game.Player.Damage.ToString();
            LevelText.Text = game.Player.UpgradeLevel.ToString();

            if (game.CurrentEnemy == null)
            {
                EnemyNameText.Text = "Нет противников";
                EnemyHealthText.Text = "";
                EnemyIconImage.Source = null;
                return;
            }

            EnemyNameText.Text = game.CurrentEnemy.Name;
            EnemyHealthText.Text = "HP: " + game.EnemyHealth;

            var icon = icons.FirstOrDefault(i => i.Name == game.CurrentEnemy.IconName);
            if (icon != null)
                EnemyIconImage.Source = new BitmapImage(new System.Uri(icon.ImagePath));
        }

        private void HitButton_Click(object sender, RoutedEventArgs e)
        {
            game.Hit();
            UpdateUI();
        }

        private void UpgradeButton_Click(object sender, RoutedEventArgs e)
        {
            if (!game.TryUpgrade())
                MessageBox.Show("Недостаточно золота для улучшения.");
            UpdateUI();
        }
    }
}