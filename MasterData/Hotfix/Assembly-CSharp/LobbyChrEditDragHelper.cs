using UnityEngine;

public class LobbyChrEditDragHelper : DragHelper
{
	public new static LobbyChrEditDragHelper GMBACJEEACH(GameObject PJIBLJBPEAO)
	{
		LobbyChrEditDragHelper lobbyChrEditDragHelper = PJIBLJBPEAO.GetComponent<LobbyChrEditDragHelper>();
		if (lobbyChrEditDragHelper == null)
		{
			lobbyChrEditDragHelper = PJIBLJBPEAO.AddComponent<LobbyChrEditDragHelper>();
		}
		return lobbyChrEditDragHelper;
	}
}
