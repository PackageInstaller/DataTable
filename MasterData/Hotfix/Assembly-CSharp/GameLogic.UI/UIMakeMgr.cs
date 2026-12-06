using UnityEngine;
using UnityEngine.SceneManagement;

namespace GameLogic.UI;

[ExecuteInEditMode]
public class UIMakeMgr : MonoBehaviour
{
	public Transform uTrans_TL;

	public Transform uTrans_TC;

	public Transform uTrans_TR;

	public Transform uTrans_ML;

	public Transform uTrans_MC;

	public Transform uTrans_MR;

	public Transform uTrans_BL;

	public Transform uTrans_BC;

	public Transform uTrans_BR;

	private void setUINode()
	{
		GameObject[] rootGameObjects = SceneManager.GetActiveScene().GetRootGameObjects();
		for (int i = 0; i < rootGameObjects.Length; i++)
		{
			UIBase[] componentsInChildren = rootGameObjects[i].GetComponentsInChildren<UIBase>();
			foreach (UIBase uIBase in componentsInChildren)
			{
				Transform transform = uTrans_TL;
				if (uIBase.AnchorPositon == UIAnchorPosition.TopCenter)
				{
					transform = uTrans_TC;
				}
				else if (uIBase.AnchorPositon == UIAnchorPosition.TopRight)
				{
					transform = uTrans_TR;
				}
				else if (uIBase.AnchorPositon == UIAnchorPosition.MiddleLeft)
				{
					transform = uTrans_ML;
				}
				else if (uIBase.AnchorPositon == UIAnchorPosition.MiddleCenter)
				{
					transform = uTrans_MC;
				}
				else if (uIBase.AnchorPositon == UIAnchorPosition.MiddleRight)
				{
					transform = uTrans_MR;
				}
				else if (uIBase.AnchorPositon == UIAnchorPosition.BottomLeft)
				{
					transform = uTrans_BL;
				}
				else if (uIBase.AnchorPositon == UIAnchorPosition.BottomCenter)
				{
					transform = uTrans_BC;
				}
				else if (uIBase.AnchorPositon == UIAnchorPosition.BottomRight)
				{
					transform = uTrans_BR;
				}
				if (uIBase.transform.parent != transform)
				{
					uIBase.transform.parent = transform;
					if (uIBase.transform.localScale.x > 10f)
					{
						uIBase.transform.localScale = Vector3.one;
					}
				}
			}
		}
	}
}
