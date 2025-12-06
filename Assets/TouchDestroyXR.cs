using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using System.Collections;

public class TouchDestroyXR : MonoBehaviour
{
    [Header("Настройки")]
    [SerializeField] private string destroyTag = "Destroyable";
    [SerializeField] private GameObject fireworksPrefab;

    private XRDirectInteractor interactor;

    void Start()
    {
        interactor = GetComponent<XRDirectInteractor>();
        if (interactor != null)
            interactor.selectEntered.AddListener(OnObjectSelected);
    }

    void OnObjectSelected(SelectEnterEventArgs args)
    {
        GameObject obj = args.interactableObject.transform.gameObject;
        if (obj.CompareTag(destroyTag))
        {
            // Создаем фейерверк, направленный ВВЕРХ
            if (fireworksPrefab != null)
            {
                // Поворачиваем на 90 градусов по X, чтобы смотрел вверх
                Quaternion upwardRotation = Quaternion.Euler(-90f, 0f, 0f);
                Instantiate(fireworksPrefab, obj.transform.position, upwardRotation);
            }

            Debug.Log("Класс");
            Destroy(obj, 2f);
        }
    }

    void OnDestroy()
    {
        if (interactor != null)
            interactor.selectEntered.RemoveListener(OnObjectSelected);
    }
}
