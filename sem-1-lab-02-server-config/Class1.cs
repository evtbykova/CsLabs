
using NUnit.Framework;

namespace sem_1_lab_02_server_config
{
    [TestFixture]
    public class ProgramTests
    {
        [Test]
        public void ValidConfiguration_ServerIsReady()
        {
            var result = Program.CheckConfiguration(30, 8, true, true, false);
            Assert.That(result, Is.EqualTo("Сервер готов к запуску."));
        }

        [Test]
        public void ZeroPlayers_LaunchIsImpossible()
        {
            var result = Program.CheckConfiguration(0, 8, true, true, false);
            Assert.That(result, Is.EqualTo("Запуск невозможен: количество игроков должно быть больше нуля."));
        }

        [Test]
        public void TooManyPlayers_LaunchIsImpossible()
        {
            var result = Program.CheckConfiguration(51, 8, true, true, false);
            Assert.That(result, Is.EqualTo("Запуск невозможен: превышено максимальное количество игроков (50)."));
        }

        [Test]
        public void NotEnoughMemory_LaunchIsImpossible()
        {
            var result = Program.CheckConfiguration(30, 2, true, true, false);
            Assert.That(result, Is.EqualTo("Запуск невозможен: серверу недостаточно оперативной памяти."));
        }

        [Test]
        public void PrivateServer_LaunchIsImpossible()
        {
            var result = Program.CheckConfiguration(30, 8, true, false, false);
            Assert.That(result, Is.EqualTo("Запуск невозможен: сервер настроен как приватный, доступ запрещён."));
        }

        [Test]
        public void BannedPlayer_LaunchIsImpossible()
        {
            var result = Program.CheckConfiguration(30, 8, true, true, true);
            Assert.That(result, Is.EqualTo("Запуск невозможен: вы забанены на этом сервере."));
        }

        [Test]
        public void SpsDisabled_LaunchWithWarning()
        {
            var result = Program.CheckConfiguration(30, 8, false, true, false);
            Assert.That(result, Is.EqualTo("Запуск возможен с предупреждением: 'Security Protection System' отключена."));
        }

        [Test]
        public void ErrorHasPriorityOverWarning()
        {
            var result = Program.CheckConfiguration(30, 8, false, false, false);
            Assert.That(result, Is.EqualTo("Запуск невозможен: сервер настроен как приватный, доступ запрещён."));
        }
    }
}