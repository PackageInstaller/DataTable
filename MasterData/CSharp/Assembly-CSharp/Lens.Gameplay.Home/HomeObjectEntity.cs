using System;
using System.Collections.Generic;
using System.Threading;
using Azur.Gameplay.Core.Misc;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.WorldHud;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Home;

public class HomeObjectEntity : AliveEntity
{
	private bool m_fadeState;

	public HomeObjectEntityData homeObjectData;

	private Dictionary<Type, BaseHomeObjectEntityComponent> m_components = new Dictionary<Type, BaseHomeObjectEntityComponent>();

	public override string className => "HomeObjectEntity";

	private void OnInitData()
	{
		m_fadeState = false;
	}

	public override void Ctor(BaseData data, BaseHandler handler = null)
	{
		homeObjectData = data as HomeObjectEntityData;
		base.Ctor(data, handler);
		OnInitData();
	}

	protected override async UniTask InitCom(CancellationToken? _token = null)
	{
		IModel model = await ModelManager.Get(StringTool.Concat(homeObjectData.homeObjectConfig.objResouce, ".prefab").GetHashCode(), null, Vector3.zero, Quaternion.identity, autoActive: true, _token);
		if ((_token.HasValue && _token.GetValueOrDefault().IsCancellationRequested) || !IsValid() || IsWaitDelete())
		{
			if (model != null)
			{
				ModelManager.Free(model);
			}
		}
		else
		{
			base.model = model;
			data.transform.Initialize(base.model.gameObject);
			data.SetCollisionType(524288);
		}
	}

	protected override async UniTask InitSystem(CancellationToken? _token = null)
	{
		await AddSystem(ClassManager.Get<HomeObjectSystem>(), _token);
		if (OnIsNeedHudSystem())
		{
			await AddSystem(ClassManager.Get<HudSystem>(), _token);
		}
		if (OnIsNeedMontageSystem())
		{
			await AddSystem(ClassManager.Get<MontageSystem>(), _token);
		}
		await AddSystem(ClassManager.Get<RenderSystem>(), _token);
		_token?.ThrowIfCancellationRequested();
		await base.InitSystem(_token);
	}

	private bool OnIsNeedMontageSystem()
	{
		return AzurWorld.HomeMgr.OnIsNeedHudSystemWithBuild(data.entityId);
	}

	private bool OnIsNeedHudSystem()
	{
		return AzurWorld.HomeMgr.OnIsNeedHudSystemWithBuild(data.entityId);
	}

	public override void OnReset()
	{
		m_fadeState = false;
		foreach (KeyValuePair<Type, BaseHomeObjectEntityComponent> component in m_components)
		{
			ClassManager.Free(component.Value);
		}
		m_components.Clear();
		base.OnReset();
	}

	public void SetFade(bool state)
	{
		if (m_fadeState != state)
		{
			GetSystem<HomeObjectSystem>().SetFade(state);
			GetSystem<HudSystem>()?.SetVisible(!state, WorldHudDefine.EHudHideReason.BuildEditing);
			m_fadeState = state;
		}
	}

	public void SetOutLine(bool state)
	{
		GetSystem<HomeObjectSystem>().SetOutlineState(state);
	}

	public void SetUpdatePriority(bool enable)
	{
		if (enable)
		{
			frameUpdatePriorityModifyMode = EFrameUpdatePriorityModifyMode.Auto;
			forceFrameUpdatePriority = EFrameUpdatePriority.MAX;
			FrameUpdatePriority = EFrameUpdatePriority.High;
		}
		else
		{
			frameUpdatePriorityModifyMode = EFrameUpdatePriorityModifyMode.Manual;
			forceFrameUpdatePriority = EFrameUpdatePriority.None;
			FrameUpdatePriority = EFrameUpdatePriority.None;
		}
	}

	public void AddComponent<T>(EntityHandle entityHandle) where T : BaseHomeObjectEntityComponent
	{
		if (!m_components.ContainsKey(typeof(T)))
		{
			T val = ClassManager.Get<T>();
			val.InitComponent(entityHandle);
			m_components.Add(typeof(T), val);
		}
	}

	public T GetComponent<T>() where T : BaseHomeObjectEntityComponent
	{
		if (!m_components.ContainsKey(typeof(T)))
		{
			return null;
		}
		return m_components.get_Item(typeof(T)) as T;
	}

	public T GetAddComponent<T>(EntityHandle entityHandle) where T : BaseHomeObjectEntityComponent
	{
		if (!m_components.ContainsKey(typeof(T)))
		{
			AddComponent<T>(entityHandle);
		}
		return m_components.get_Item(typeof(T)) as T;
	}
}
