using System.Collections.Generic;
using Spine;
using Spine.Unity;
using UnityEngine;

public class BattleEditMapPointUnit : IBattleEditDragElement
{
	private Transform _parent;

	public GameObject gameObject { get; private set; }

	public MapPointUnitData data { get; private set; }

	public BattleEditMapPointUnit(Transform parent, MapPointUnitData data)
	{
		_parent = parent;
		this.data = data;
		Refresh();
	}

	public void Refresh()
	{
		if (this.gameObject != null)
		{
			DestroySelf();
		}
		string text = data.GetPath();
		string text2 = "Battle/Characters2D/invalid_spine";
		if (text == null)
		{
			Debug.LogError("没有找到单位配置：" + data.cardId + "，使用无效spine资源");
			text = text2;
		}
		GameObject gameObject = WMResources.Load<GameObject>(text);
		if (gameObject == null)
		{
			Debug.LogError("没有找到文件路径：" + text + "，使用无效spine资源");
			text = text2;
			gameObject = WMResources.Load<GameObject>(text);
		}
		GameObject gameObject2 = Object.Instantiate(gameObject);
		Animator componentInChildren = gameObject2.GetComponentInChildren<Animator>();
		componentInChildren.runtimeAnimatorController = WMResources.Load<RuntimeAnimatorController>("Battle/AnimatorController/common_spine_anim_Controller.controller");
		this.gameObject = gameObject2;
		gameObject2.transform.parent = _parent;
		Vector3 worldPos = MapGridLayout.inst.ToWorldPos(data.pos);
		RefreshPosition(worldPos);
		BattleEditGridArtItem.AdapterRotateByCamera(gameObject2, MapGridData.DEFALUT_ROTATE);
		RefreshRotate();
		RefreshDataByCtrl();
	}

	private void RefreshPosition(Vector3 worldPos)
	{
		gameObject.transform.position = worldPos;
	}

	public void RefreshRotate()
	{
		FaceTo faceTo = data.faceTo;
		SkeletonMecanim componentInChildren = gameObject.GetComponentInChildren<SkeletonMecanim>();
		Skeleton skeleton = componentInChildren.skeleton;
		if (skeleton != null)
		{
			skeleton.ScaleX = ((faceTo == FaceTo.Right) ? 1 : (-1));
		}
	}

	public void DestroySelf()
	{
		Object.DestroyImmediate(gameObject);
	}

	public void RefreshDataByCtrl()
	{
		BoxCollider componentInChildren = gameObject.GetComponentInChildren<BoxCollider>();
		List<GridVector> gridsPosOffset = GridVectorHelper.GetGridsPosOffset(componentInChildren, rotate: false);
		data.gridsPos.Clear();
		float num = 2.1474836E+09f;
		for (int i = 0; i < gridsPosOffset.Count; i++)
		{
			GridVector gridVector = data.pos + gridsPosOffset.get_Item(i);
			MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(gridVector);
			if (byPos != null)
			{
				data.gridsPos.Add(gridVector);
				num = Mathf.Min(num, byPos.height);
			}
		}
		Vector3 position = gameObject.transform.position;
		position.y = num;
		RefreshPosition(position);
	}

	public EditDragType GetDragType()
	{
		return EditDragType.Unit;
	}
}
