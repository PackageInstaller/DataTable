using UnityEngine;

namespace Lens.Gameplay.Home;

public class HomeBuildBlockInteractLightGrid
{
	public GameObject go;

	private RectTransform gridRect;

	private RectTransform gridPetRect;

	private Vector2 gridSize;

	public HomeBuildBlockInteractLightGrid(GameObject go, Vector2 gridSize)
	{
		this.go = go;
		go.SetActive(value: false);
		gridRect = go.GetComponent<RectTransform>();
		gridRect.sizeDelta = gridSize;
		gridPetRect = go.transform.Find("pet").GetComponent<RectTransform>();
		gridPetRect.gameObject.SetActive(value: true);
		gridPetRect.anchoredPosition = Vector2.zero;
		gridPetRect.sizeDelta = gridSize;
	}

	public void SetLightGridPos(Vector2 gridPos)
	{
		gridRect.anchoredPosition = gridPos;
	}

	public void Show()
	{
		go.SetActive(value: true);
	}

	public void Hide()
	{
		go.SetActive(value: false);
	}
}
