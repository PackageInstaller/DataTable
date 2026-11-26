using System.Collections.Generic;
using System.Threading;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.ItemBehaviour;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class ItemEntity : AliveEntity
{
	public new ItemData data;

	private int m_entityId;

	public new ItemHandler handler;

	protected Animator m_animator;

	protected bool m_hasLoadedConfig;

	private int m_noticeElementMonitorId = -1;

	public override string className => "ItemEntity";

	public override void Ctor(BaseData data, BaseHandler handler = null)
	{
		this.data = data as ItemData;
		m_entityId = this.data.entityId;
		this.handler = (ItemHandler)handler;
		base.Ctor(data, this.handler);
	}

	public override async UniTask Initialize(EntityHandle bindHandle, CancellationToken? _token = null)
	{
		data.SetCanBeCollisionChecked(b: false);
		await base.Initialize(bindHandle, _token);
	}

	protected override async UniTask InitCom(CancellationToken? _token = null)
	{
		long modelId = 0L;
		foreach (KeyValuePair<string, string> item in TDBaseTable<TDBattlefieldItemTable, TDBattlefieldItem, int>.GetData(data.configId).GetModelParam())
		{
			modelId = item.Value.GetHashCode();
		}
		model = await ModelManager.Get(modelId, null, Vector3.zero, Quaternion.identity, autoActive: true, _token);
		_token?.ThrowIfCancellationRequested();
		if (model == null)
		{
			MJLog.LogError("模型未加载到，模型ID为：{0}", modelId);
		}
		data.transform.Initialize(model.gameObject);
		data.SetPosition(data.bornPos);
		data.SetRotation(data.bornRot);
		Animator animator = model.Get<Animator>();
		if (animator != null)
		{
			animator.speed = 1f;
		}
		await base.InitCom(_token);
	}

	protected override async UniTask InitSystem(CancellationToken? _token = null)
	{
		await AddSystem(ClassManager.Get<AliveElementSystem>(), _token);
		await AddSkillSystem(_token);
		await AddSystem(ClassManager.Get<EffectSystem>(), _token);
		await AddSystem(ClassManager.Get<BNetSyncSystem>());
		await AddSystem(ClassManager.Get<RenderSystem>(), _token);
		await AddSystem(ClassManager.Get<AliveTriggerSystem>(), _token);
		if (data.summonProperty.itemUseHpBar)
		{
			await AddSystem(ClassManager.Get<FloatingBarSystem>(), _token);
		}
		if (data.summonProperty.IsSummon())
		{
			data.SetPlayerNetworkState(ServiceProxy.Instance.Get<SummonService>().GetNetWorkState(data.UUID));
		}
		RefreshItemControlState();
		await base.InitSystem(_token);
	}

	protected override void OnChangePlayerNetworkStateHandler()
	{
		base.OnChangePlayerNetworkStateHandler();
		RefreshItemControlState();
	}

	private void RefreshItemControlState()
	{
		AddSkillSystem();
		if (!data.isMainControl)
		{
			RemoveSystem<AliveGraphSystem>();
		}
		else if (data.itemConfig.itemType == 0)
		{
			AddSystem(ClassManager.Get<AliveGraphSystem>());
		}
	}

	public override void OnBorn()
	{
		base.OnBorn();
		m_hasLoadedConfig = false;
		LoadConfig();
		m_hasLoadedConfig = true;
		RegisterElementCheck();
	}

	protected virtual void RegisterElementCheck()
	{
		if (data.isMainControl)
		{
			m_noticeElementMonitorId = ElementMonitorManager.RegisterCheck(m_entityId, FitNoticeElementId, OnNoticeElementAdded);
		}
	}

	protected virtual bool FitNoticeElementId(ElementSnapshot snapshot)
	{
		return snapshot.elementId == 15001;
	}

	protected virtual void OnNoticeElementAdded(ElementSnapshot snapshot)
	{
		if (snapshot.elementId == 15001)
		{
			ItemBehaviourUtil.GoDie(this);
		}
	}

	public override void OnUpdate()
	{
		if (m_hasLoadedConfig)
		{
			base.OnUpdate();
			UpdateAnimatorSpeed();
			animatorNetWork.CheckAnimChanged();
		}
	}

	protected virtual void UpdateAnimatorSpeed()
	{
		if (model != null && _bindHandle != null && _bindHandle.IsValid() && data.isMainControl && !(m_animator == null) && data.owner != null && data.owner.IsValid())
		{
			AliveEntity entity = _bindHandle.GetEntity<AliveEntity>();
			m_animator.speed = entity.timeScale;
		}
	}

	protected virtual void LoadConfig()
	{
		if (data.itemConfig.itemType == 0)
		{
			return;
		}
		foreach (KeyValuePair<string, float> item in data.itemConfig.GetParam())
		{
			data.behaviourData.SetValue(item.Key, item.Value);
		}
		foreach (KeyValuePair<string, string> item2 in data.itemConfig.GetStringParam())
		{
			data.behaviourData.SetValue(item2.Key, item2.Value);
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		m_hasLoadedConfig = false;
		if (m_noticeElementMonitorId >= 0)
		{
			ElementMonitorManager.UnRegisterCheck(m_entityId, m_noticeElementMonitorId);
			m_noticeElementMonitorId = -1;
		}
	}

	public virtual void StartDie(CommonSummonAgent.ESummonDieType summonDieType)
	{
	}
}
