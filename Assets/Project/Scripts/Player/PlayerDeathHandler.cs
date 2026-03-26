using UnityEngine;
using VContainer;

public class PlayerDeathHandler : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject wholeCarVisuals; 
    [SerializeField] private GameObject wreckageVisuals;  
    [SerializeField] private Rigidbody wreckageRigidbody; 
    [SerializeField] private ParticleSystem explosionEffect; 

    private Health playerHealth;
    private Camera mainCamera;
    private UIManager uiManager;

    [Inject]
    public void Construct(Camera mainCamera, UIManager uiManager)
    {
        this.mainCamera = mainCamera;
        this.uiManager = uiManager;
    }

    private void Start()
    {
        this.playerHealth = GetComponent<Health>();

        if (this.playerHealth != null)
        {
            this.playerHealth.OnDied += this.HandlePlayerDeath;
        }

        if (this.wreckageVisuals != null)
        {
            this.wreckageVisuals.SetActive(false);

        }
    }

    private void OnDestroy()
    {
        if (this.playerHealth != null) this.playerHealth.OnDied -= this.HandlePlayerDeath;
    }

    private void HandlePlayerDeath()
    {
        Debug.Log("<color=red>Player Car Destroyed!</color>");

        if (this.mainCamera != null)
        {
            this.mainCamera.transform.SetParent(null); 
        }

        if (this.wholeCarVisuals != null)
        {
            this.wholeCarVisuals.SetActive(false);
        }
       
        if (this.wreckageVisuals != null)
        {
            this.wreckageVisuals.SetActive(true);

            Vector3 randomExplosionForce = new Vector3(Random.Range(-5f, 5f), Random.Range(10f, 15f));

            if (this.wreckageRigidbody != null)
            {
                this.wreckageRigidbody.AddForce(randomExplosionForce, ForceMode.Impulse);
                this.wreckageRigidbody.AddTorque(Random.insideUnitSphere * 10f, ForceMode.Impulse); 
            }
        }

        if (this.explosionEffect != null)
        {
            ParticleSystem effect = Instantiate(this.explosionEffect, this.wreckageVisuals.transform.position + Vector3.up, Quaternion.identity);
            effect.Play();
        }

        if (TryGetComponent(out Collider col)) col.enabled = false;
        if (TryGetComponent(out Rigidbody rb)) rb.isKinematic = true;  

    }
}