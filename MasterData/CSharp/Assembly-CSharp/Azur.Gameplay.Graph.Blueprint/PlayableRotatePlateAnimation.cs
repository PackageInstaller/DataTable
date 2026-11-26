using System.Collections.Generic;
using Azur.Gameplay.Log;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("03fcfc")]
[Name("龙人转盘 动画", 0)]
[Category("WorldNodes/Functions/通用玩法")]
[Description("临时动画")]
public class PlayableRotatePlateAnimation : FlowNode
{
	[Name("玩法状态", 0)]
	public BBParameter<RotatePlateData> rotatePlateData;

	[Name("根节点名称", 0)]
	public BBParameter<List<string>> subRoots;

	private ValueInput<EntityHandle> mainEntity;

	private ValueInput<float> m_AnimTime;

	private ValueInput<float> leftOffset;

	private ValueInput<float> rightOffset;

	protected override void RegisterPorts()
	{
		mainEntity = AddValueInput<EntityHandle>("玩法对象");
		m_AnimTime = AddValueInput<float>("动画时长");
		leftOffset = AddValueInput<float>("左移位移");
		rightOffset = AddValueInput<float>("右移位移");
		FlowOutput o = AddFlowOutput("out");
		AddFlowInput("in", (Flow f) =>
		{
			PlayOpenDoor();
			o.Call(f);
		});
	}

	private void PlayOpenDoor()
	{
		List<Transform> list = new List<Transform>();
		List<Transform> list2 = new List<Transform>();
		Transform transform = mainEntity.value.entity.transform.gameObject.transform.Find("pre_dragonbornruin_under_gate_03/fbx_dragonbornruin_under_gate_03/fbx_dragonbornruin_under_gate_03_03");
		if ((object)transform == null)
		{
			MJLog.LogError("龙人转盘 查找失败 左边门");
		}
		list2.Add(transform);
		Transform transform2 = mainEntity.value.entity.transform.gameObject.transform.Find("pre_dragonbornruin_under_gate_03/fbx_dragonbornruin_under_gate_03/fbx_dragonbornruin_under_gate_03_02");
		if ((object)transform2 == null)
		{
			MJLog.LogError("龙人转盘 查找失败 右边门");
		}
		list.Add(transform2);
		Transform transform3 = mainEntity.value.entity.transform.gameObject.transform.Find("target");
		if ((object)transform3 == null)
		{
			MJLog.LogError("龙人转盘 查找失败 转盘");
		}
		list2.Add(transform3);
		List<Transform> list3 = new List<Transform>();
		List<Transform> list4 = new List<Transform>();
		foreach (KeyValuePair<int, List<RotatePlateData.BlockData>> blockState in rotatePlateData.value.blockStates)
		{
			foreach (RotatePlateData.BlockData item5 in blockState.Value)
			{
				int orientation = item5.orientation;
				if (orientation >= 1 && orientation <= 4)
				{
					Transform transform4 = mainEntity.value.entity.transform.gameObject.transform.Find($"{subRoots.value.get_Item(blockState.Key)}/{3 - blockState.Key}-{item5.originPos}");
					if ((object)transform4 == null)
					{
						MJLog.LogError("龙人转盘 查找失败 {0}-{1}", 3 - blockState.Key, item5.originPos);
					}
					list4.Add(transform4);
				}
				orientation = item5.orientation;
				if (orientation >= 5 && orientation <= 8)
				{
					Transform transform5 = mainEntity.value.entity.transform.gameObject.transform.Find($"{subRoots.value.get_Item(blockState.Key)}/{3 - blockState.Key}-{item5.originPos}");
					if ((object)transform5 == null)
					{
						MJLog.LogError("龙人转盘 查找失败 {0}-{1}", 3 - blockState.Key, item5.originPos);
					}
					list3.Add(transform5);
				}
			}
		}
		Vector3 vector = transform.transform.position;
		Vector3 vector2 = transform.transform.localPosition + new Vector3(rightOffset.value, 0f, 0f);
		Vector3 normalized = (transform.transform.TransformPoint(vector2) - vector).normalized;
		Vector3 vector3 = transform2.transform.position;
		Vector3 normalized2 = (transform2.transform.TransformPoint(transform2.transform.localPosition + new Vector3(leftOffset.value, 0f, 0f)) - vector3).normalized;
		RotatePlateData value = rotatePlateData.value;
		if (value.runningTween == null)
		{
			value.runningTween = new List<TweenerCore<Vector3, Vector3, VectorOptions>>();
		}
		foreach (Transform item6 in list)
		{
			float endValue = item6.localPosition.x + leftOffset.value;
			TweenerCore<Vector3, Vector3, VectorOptions> item = item6.DOLocalMoveX(endValue, m_AnimTime.value).SetEase(Ease.InOutQuad);
			rotatePlateData.value.runningTween.Add(item);
		}
		foreach (Transform item7 in list2)
		{
			float endValue2 = item7.localPosition.x + rightOffset.value;
			TweenerCore<Vector3, Vector3, VectorOptions> item2 = item7.DOLocalMoveX(endValue2, m_AnimTime.value).SetEase(Ease.InOutQuad);
			rotatePlateData.value.runningTween.Add(item2);
		}
		foreach (Transform item8 in list3)
		{
			Vector3 endValue3 = item8.position + normalized2 * Mathf.Abs(leftOffset.value);
			TweenerCore<Vector3, Vector3, VectorOptions> item3 = item8.DOMove(endValue3, m_AnimTime.value).SetEase(Ease.InOutQuad);
			rotatePlateData.value.runningTween.Add(item3);
		}
		foreach (Transform item9 in list4)
		{
			Vector3 endValue4 = item9.position + normalized * Mathf.Abs(rightOffset.value);
			TweenerCore<Vector3, Vector3, VectorOptions> item4 = item9.DOMove(endValue4, m_AnimTime.value).SetEase(Ease.InOutQuad);
			rotatePlateData.value.runningTween.Add(item4);
		}
	}
}
