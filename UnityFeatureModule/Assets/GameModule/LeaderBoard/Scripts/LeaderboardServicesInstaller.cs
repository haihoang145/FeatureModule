namespace GameModule.LeaderBoard.Scripts
{
#if FIREBASE_LEADERBOARD

    using FirebaseAuthentication.FirebaseApp;
#endif
    using Zenject;

    public class LeaderboardServicesInstaller : Installer<LeaderboardServicesInstaller>
    {
        public override void InstallBindings()
        {
#if FIREBASE_LEADERBOARD
            this.Container.Bind<ILeaderboardsService>().To<FirebaseLeaderboardsWrapper>().AsCached().NonLazy();
            FirebaseAuthenticationInstaller.Install(this.Container);
#elif UNITY_LEADERBOARD
            this.Container.Bind<ILeaderboardsService>().To<UnityLeaderboardsWrapper>().AsCached().NonLazy();
#endif
        }
    }
}