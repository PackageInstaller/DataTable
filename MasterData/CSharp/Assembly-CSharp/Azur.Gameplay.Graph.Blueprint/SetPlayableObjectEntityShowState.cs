using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.WorldPlayable;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.Interface;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("FBFF88")]
[Name("通用玩法 设置玩法组内对象显示隐藏", 0)]
[Category("世界/玩法")]
[Description("处理自身玩法组内的Entity对象的显示或者隐藏")]
public class SetPlayableObjectEntityShowState : WorldFlowNode
{
	[Name("是否使用单个index去查找玩法对象", 0)]
	[GatherPortsCallback]
	public bool IsFindSingleIndex;

	[Name("使用渐隐", 0)]
	[GatherPortsCallback]
	public bool isFade;

	[Name("隐藏原因", 0)]
	public EEntityHideSource reason = EEntityHideSource.BluePrintCommon;

	private FlowOutput m_Success;

	private FlowOutput m_Failure;

	private FlowOutput m_FadeEnd;

	private ValueInput<int> m_PuzzleObjectId;

	private ValueInput<List<int>> m_PuzzleObjectIds;

	private ValueInput<List<string>> m_PuzzleObjectTags;

	private ValueInput<float> m_FadeTime;

	private int m_FadeRemainCount;

	protected override void RegisterPorts()
	{
		AddFlowInput("Visible", OnInputVisible);
		AddFlowInput("Invisible", OnInputInvisible);
		m_Success = AddFlowOutput("Success");
		if (isFade)
		{
			m_FadeEnd = AddFlowOutput("FadeEnd");
		}
		m_Failure = AddFlowOutput("Failure");
		if (IsFindSingleIndex)
		{
			m_PuzzleObjectId = AddValueInput<int>("index");
		}
		m_PuzzleObjectIds = AddValueInput<List<int>>("index List");
		m_PuzzleObjectTags = AddValueInput<List<string>>("tag List");
		if (isFade)
		{
			m_FadeTime = AddValueInput<float>("FadeTime");
		}
	}

	private void OnInputVisible(Flow f)
	{
		OnInput(isShow: true, f);
	}

	private void OnInputInvisible(Flow f)
	{
		OnInput(isShow: false, f);
	}

	private void OnInput(bool isShow, Flow f)
	{
		if (Check(isShow))
		{
			m_Success.Call(f);
		}
		else
		{
			m_Failure.Call(f);
		}
	}

	private bool Check(bool isShow)
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit == null)
		{
			return false;
		}
		HashSet<EntityHandle> value;
		using (AzurCollectionPool<HashSet<EntityHandle>, EntityHandle>.Get(out value))
		{
			List<IPlayableObject> value2;
			using (AzurCollectionPool<List<IPlayableObject>, IPlayableObject>.Get(out value2))
			{
				if (m_PuzzleObjectTags.value != null)
				{
					for (int i = 0; i < m_PuzzleObjectTags.value.Count; i++)
					{
						playableUnit.FindIPlayableObjects(m_PuzzleObjectTags.value.get_Item(i), ref value2);
						foreach (IPlayableObject item in value2)
						{
							if (item.TryGetWorldEntity(out var entityHandle))
							{
								value.Add(entityHandle);
							}
						}
					}
				}
				if (m_PuzzleObjectIds.value != null)
				{
					for (int j = 0; j < m_PuzzleObjectIds.value.Count; j++)
					{
						IPlayableObject playableObject2 = playableUnit.FindIPlayableObject(m_PuzzleObjectIds.value.get_Item(j));
						if (playableObject2 != null && playableObject2.TryGetWorldEntity(out var entityHandle2))
						{
							value.Add(entityHandle2);
						}
					}
				}
				if (IsFindSingleIndex)
				{
					IPlayableObject playableObject3 = playableUnit.FindIPlayableObject(m_PuzzleObjectId.value);
					if (playableObject3 != null && playableObject3.TryGetWorldEntity(out var entityHandle3))
					{
						value.Add(entityHandle3);
					}
				}
				m_FadeRemainCount = 0;
				bool result = false;
				foreach (EntityHandle item2 in value)
				{
					if (item2 == null || !item2.IsValid())
					{
						continue;
					}
					if (isFade)
					{
						if (DoFade(item2, isShow, m_FadeTime.value, OnFadeEnd))
						{
							m_FadeRemainCount++;
						}
						else
						{
							AzurWorld.visbleMgr.SetEntityVisible(isShow, item2.entity.data.entityId, reason);
						}
					}
					else
					{
						AzurWorld.visbleMgr.SetEntityVisible(isShow, item2.entity.data.entityId, reason);
					}
					result = true;
				}
				return result;
			}
		}
	}

	private bool DoFade(EntityHandle entityHandle, bool isShow, float fadeTime, Action<WorldEntity, EFadeMode> onComplete = null)
	{
		WorldEntity entity = entityHandle.GetEntity<WorldEntity>();
		if (entity != null && entity.IsValid())
		{
			GraduallyFadeArgs graduallyFadeArgs = ClassManager.Get<GraduallyFadeArgs>();
			graduallyFadeArgs.visible = isShow;
			graduallyFadeArgs.duration = fadeTime;
			graduallyFadeArgs.endCallback = () =>
			{
				onComplete?.Invoke(entity, isShow ? EFadeMode.FadeIn : EFadeMode.FadeOut);
			};
			entity.Transmit(ETransmitType.GraduallyFade, graduallyFadeArgs);
			graduallyFadeArgs.Free();
			return true;
		}
		return false;
	}

	private void OnFadeEnd(WorldEntity entity, EFadeMode fadeMode)
	{
		m_FadeRemainCount--;
		if (m_FadeRemainCount <= 0)
		{
			m_FadeEnd?.Call(Flow.New);
		}
		bool show = fadeMode == EFadeMode.FadeIn;
		AzurWorld.visbleMgr.SetEntityVisible(show, entity.data.entityId, reason);
	}
}
