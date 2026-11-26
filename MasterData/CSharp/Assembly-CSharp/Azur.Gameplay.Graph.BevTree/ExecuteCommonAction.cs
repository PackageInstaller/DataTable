using System.Collections.Generic;
using Azur.Gameplay.CommonAction;
using Azur.Gameplay.Core.Pool;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Name("执行CommonAction", 0)]
[Description("执行CommonAction")]
public class ExecuteCommonAction : CommonUpdateBaseAction
{
	[Name("ActionData列表", 0)]
	public BBParameter<List<CommonActionDataBase>> actionDataList;

	[Name("最小执行时间", 0)]
	public BBParameter<float> minPlayTime = 30f;

	[Name("是否随机播放动作", 0)]
	public BBParameter<bool> isRandomAction = false;

	[Name("倒计时时间", 0)]
	public BBParameter<float> passTime;

	private CommonActionExecutor m_CommonActionExecutor;

	private int m_ActionIndex = -1;

	private float m_MinPlayTime;

	private bool m_IsRandomAction;

	private float m_PassTime;

	protected override EStartStatus OnStart()
	{
		InitData();
		InitExecutor();
		CheckEnd();
		return EStartStatus.Running;
	}

	protected override bool OnPlay()
	{
		m_PassTime += deltaTime;
		m_CommonActionExecutor?.Update(deltaTime);
		CheckEnd();
		return true;
	}

	protected override void OnEnd(bool interrupted)
	{
		RecycleExecutor();
	}

	protected override void OnReset()
	{
		m_ActionIndex = -1;
		m_CommonActionExecutor = null;
		ResetData();
	}

	private void InitData()
	{
		m_MinPlayTime = minPlayTime.value;
		m_IsRandomAction = isRandomAction.value;
		m_PassTime = passTime.value;
	}

	private void ResetData()
	{
		m_MinPlayTime = 0f;
		m_IsRandomAction = false;
		m_PassTime = 0f;
	}

	private void InitExecutor()
	{
		RecycleExecutor();
		m_CommonActionExecutor = PoolManager.Instance.FastGet<CommonActionExecutor>();
		m_ActionIndex = -1;
	}

	private void RecycleExecutor()
	{
		if (m_CommonActionExecutor != null)
		{
			m_CommonActionExecutor.Dispose();
			PoolManager.Instance.FastRecycle(m_CommonActionExecutor);
			m_CommonActionExecutor = null;
		}
	}

	protected void CheckEnd()
	{
		if (m_CommonActionExecutor == null)
		{
			OnEndPlay(success: false);
		}
		else
		{
			if (m_CommonActionExecutor.IsRunning())
			{
				return;
			}
			if (m_PassTime > m_MinPlayTime)
			{
				RecycleExecutor();
				OnEndPlay();
			}
			else if (actionDataList.value.Count != 0)
			{
				if (m_IsRandomAction)
				{
					m_ActionIndex = Random.Range(0, actionDataList.value.Count);
				}
				else
				{
					m_ActionIndex = (m_ActionIndex + 1) % actionDataList.value.Count;
				}
				List<ICommonActionData> list = AzurCollectionPool<List<ICommonActionData>, ICommonActionData>.Get();
				list.Clear();
				list.Add(actionDataList.value.get_Item(m_ActionIndex));
				m_CommonActionExecutor.Stop();
				m_CommonActionExecutor.Init(list);
				m_CommonActionExecutor.SetBlackBoard("entityId", entity.GetEntity<AliveEntity>().data.entityId);
				m_CommonActionExecutor.Start();
				list.Clear();
				AzurCollectionPool<List<ICommonActionData>, ICommonActionData>.Release(list);
			}
		}
	}
}
