using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

public class PorteInteraction : MonoBehaviour
{
    private BoxCollider2D _boxCollider;
    private bool _colliding = false;
    [SerializeField] private string niveauSuivant;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _boxCollider = GetComponent<BoxCollider2D>();
        if (niveauSuivant == null)
        {
            niveauSuivant = "Scenes/Tuto01";
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;
        _colliding = true;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            _colliding = false;
        }
    }
    
    public void Ouvrir()
    {
        if (_colliding)
        {
            SceneManager.LoadScene(niveauSuivant);
        }
    }

}
