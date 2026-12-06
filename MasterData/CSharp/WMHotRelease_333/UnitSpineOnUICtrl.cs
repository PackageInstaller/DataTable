using Spine.Unity;
using UnityEngine;

public class UnitSpineOnUICtrl : HotBehaviour
{
	private SkeletonGraphic _sg;

	public static UnitSpineOnUICtrl Show(Transform parent, string modelName, float scale = 1f)
	{
		UnitSpineOnUICtrl unitSpineOnUICtrl = LogicUtils.AddChild<UnitSpineOnUICtrl>(parent, "ScenePrefabs/UnitSpineUI/UnitSpineOnUI.prefab", -1, string.Empty);
		unitSpineOnUICtrl.transform.localScale = scale * Vector3.one;
		RectTransform component = unitSpineOnUICtrl.GetComponent<RectTransform>();
		component.anchoredPosition3D = Vector3.zero;
		unitSpineOnUICtrl.Refresh(modelName);
		return unitSpineOnUICtrl;
	}

	public void Refresh(string modelName)
	{
		if (_sg == null)
		{
			_sg = GetComponent<SkeletonGraphic>();
		}
		GameObject gameObject = WMResources.Load(modelName + ".prefab") as GameObject;
		_sg.skeletonDataAsset = gameObject.GetComponentInChildren<SkeletonMecanim>().skeletonDataAsset;
		_sg.Initialize(overwrite: true);
		PlayAnim(AnimState.idle, loop: true);
	}

	public void PlayAnim(AnimState state, bool loop)
	{
		_sg.startingAnimation = state.ToString().ToLower();
		_sg.startingLoop = loop;
		_sg.Initialize(overwrite: true);
	}

	public void SetFreeze(bool freeze)
	{
		_sg.freeze = freeze;
	}
}
