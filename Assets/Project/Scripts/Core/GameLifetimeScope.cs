using UnityEngine;
using VContainer;
using VContainer.Unity;

public class GameLifetimeScope : LifetimeScope
{
    [SerializeField] private Camera mainCamera;
    [SerializeField] private PlayerController player; // “воЇ авто
    
    protected override void Configure(IContainerBuilder builder)
    {
        builder.RegisterComponent(this.mainCamera);

        builder.RegisterComponent(this.player);

        builder.RegisterComponentInHierarchy<EnemySpawner>();
        builder.RegisterEntryPoint<GameManager>().AsSelf();
        builder.RegisterComponentInHierarchy<UIManager>();
        builder.Register<WalletManager>(Lifetime.Singleton);
        builder.Register<LevelManager>(Lifetime.Singleton);
        builder.RegisterComponentInHierarchy<RoadGenerator>();
        
    }
}