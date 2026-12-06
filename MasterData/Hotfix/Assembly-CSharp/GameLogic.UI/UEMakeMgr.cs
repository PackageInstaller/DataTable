using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GameLogic.UI;

[ExecuteInEditMode]
public class UEMakeMgr : MonoBehaviour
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

	private UIBase _simuUB;

	private List<AnimationClip> _listSimuAnim;

	private float _simuAccum;

	public void SimualteAnim(UIBase in_ub, List<AnimationClip> in_listSimulateAnim)
	{
		resetNowAnim();
		_simuUB = in_ub;
		_listSimuAnim = in_listSimulateAnim;
		_simuAccum = 0f;
	}

	private void resetNowAnim()
	{
	}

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

	private void updateAnimSimu(float in_deltaTime)
	{
		if (_listSimuAnim == null || _simuUB == null)
		{
			return;
		}
		for (int i = 0; i < _listSimuAnim.Count; i++)
		{
			AnimationClip animationClip = _listSimuAnim.get_Item(i);
			if (!(animationClip == null) && !(_simuAccum > animationClip.length))
			{
				float num = _simuAccum;
				if (num + in_deltaTime >= animationClip.length)
				{
					num = animationClip.length;
				}
				animationClip.SampleAnimation(_simuUB.gameObject, num);
			}
		}
		_simuAccum += in_deltaTime;
	}
}
