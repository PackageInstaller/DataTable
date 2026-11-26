using System;
using System.Collections.Generic;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

public class ChiyoPerformance
{
	public BBParameter<List<int>> waveConfigIdList;

	[Tooltip("玩法的根位置基准entity,旋转的轴以这个entity对应GameObject的y方向定义")]
	public BBParameter<EntityWrap> rootTransformEntity;

	public BBParameter<List<EntityWrap>> baffleEntities;

	private ChiyoPerformanceController m_Controller;

	public Action<bool> onSettleCb;

	public Action onOutOfGameCb;

	public bool IsValid
	{
		get
		{
			ChiyoPerformanceController controller = m_Controller;
			if (controller == null)
			{
				return true;
			}
			return controller.state != EChiyoPerformanceState.Invalid;
		}
	}

	public void Init(ChiyoViewInitData viewInitData, ChiyoInitData initData)
	{
		if (m_Controller != null)
		{
			ClassManager.Free(m_Controller);
			m_Controller = null;
		}
		if (waveConfigIdList?.value != null)
		{
			m_Controller = ClassManager.Get<ChiyoPerformanceController>();
			m_Controller.Init(waveConfigIdList.value, rootTransformEntity.value.entity.entity as AliveEntity, viewInitData, initData, OnSettle, OnOutOfGame);
		}
	}

	public void Start()
	{
		if (m_Controller != null)
		{
			m_Controller.Start();
		}
	}

	public void Stop()
	{
		if (m_Controller != null)
		{
			m_Controller.Stop();
		}
	}

	public void Update(float deltaTime)
	{
		if (m_Controller != null)
		{
			m_Controller.Update(deltaTime);
		}
	}

	public void Dispose()
	{
		if (m_Controller != null)
		{
			ClassManager.Free(m_Controller);
			m_Controller = null;
		}
		onSettleCb = null;
		onOutOfGameCb = null;
	}

	private void OnSettle(bool isWin)
	{
		onSettleCb?.Invoke(isWin);
	}

	private void OnOutOfGame()
	{
		onOutOfGameCb?.Invoke();
	}
}
