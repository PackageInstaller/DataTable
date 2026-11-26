using Azur.Gameplay.Condition;
using Azur.Gameplay.Core;
using Azur.Gameplay.Log;
using Azur.Gameplay.Units;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Azur.Gameplay.EEP;

public class EEPUnit : AzurUnit
{
	public enum EEPStatus
	{
		None,
		Create,
		WaitingTrigger,
		Trigger,
		Running,
		End
	}

	private int m_EepID;

	private uint m_DynamicID;

	private EEPBehavior m_EEPBehavior;

	private int m_AOIItemSID;

	private int m_WorldConditionID;

	private EEPProcess m_Process;

	private EEPStatus m_EEPStatus;

	public EEPCreateData createData { get; set; }

	public bool isLoaded => m_EEPBehavior != null;

	public bool isEnded => m_EEPStatus == EEPStatus.End;

	public EEPProcess process => m_Process;

	protected override void OnCreate(VarList varlist = null)
	{
		int num = varlist.GetInt(0);
		int templateID = varlist.GetInt(1);
		m_EepID = num;
		if (num == 0)
		{
			m_DynamicID = varlist.GetUint(2);
			Vector3 v = varlist.GetV3(3);
			Quaternion quaternion = varlist.GetQuaternion(4);
			createData = EEPCreateDataFactory.MakeEEPCreateDataWithTemplate(v, quaternion, templateID);
		}
		else
		{
			createData = EEPCreateDataFactory.MakeEEPCreateData(num, templateID);
		}
		if (createData.conditionData != null)
		{
			IBaseCond baseCond = AzurWorld.ConditionMgr.CreateCond(createData.conditionData, OnConditionChange);
			m_WorldConditionID = baseCond.GetId();
			OnConditionChange(m_WorldConditionID);
		}
		else
		{
			CreatePoint();
		}
		m_Process = new EEPProcess();
	}

	protected override void OnDispose(VarList varlist = null)
	{
		if (createData != null)
		{
			ClassManager.Free(createData);
			createData = null;
		}
		RemovePoint();
		InternalDestroyEEPBehavior();
		m_EepID = 0;
		m_DynamicID = 0u;
		m_Process.OnReset();
		m_Process = null;
		m_EEPStatus = EEPStatus.None;
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (m_EEPStatus != EEPStatus.End)
		{
			m_Process.Update(deltaTime);
			if (m_Process.IsEnd())
			{
				m_EEPStatus = EEPStatus.End;
			}
		}
	}

	protected override void OnWorldUpdate(float deltaTime)
	{
	}

	public uint GetEEPUniqueID()
	{
		if (m_DynamicID != 0)
		{
			return m_DynamicID;
		}
		return (uint)m_EepID;
	}

	private void CreatePoint()
	{
		if (m_AOIItemSID == 0)
		{
			m_AOIItemSID = AzurWorld.AOI.CreateEEP(m_EepID, createData.position, OnCreateEEPBehavior, OnDestroyEEPBehavior);
			m_EEPStatus = EEPStatus.Create;
		}
	}

	private void RemovePoint()
	{
		if (m_AOIItemSID > 0)
		{
			AzurWorld.AOI.RemoveItem(m_AOIItemSID);
			m_AOIItemSID = 0;
		}
	}

	private void InternalCreateEEPBehavior()
	{
		m_EEPStatus = EEPStatus.WaitingTrigger;
		if (!m_EEPBehavior)
		{
			m_EEPBehavior = AzurWorld.EEPMgr.BehaviorPool.Get();
			AzurWorld.Instance.SetGameObjectAttachToNode(m_EEPBehavior.gameObject, "[Node-EEPNode]");
			m_EEPBehavior.Init(createData, m_DynamicID);
			m_EEPBehavior.EventOnTrigger += OnTriggerEnter;
		}
	}

	private void InternalDestroyEEPBehavior()
	{
		if ((bool)m_EEPBehavior)
		{
			m_EEPBehavior.EventOnTrigger -= OnTriggerEnter;
			AzurWorld.EEPMgr.BehaviorPool.Free(m_EEPBehavior);
			m_EEPBehavior = null;
		}
	}

	private void PlayProcess(int startStepIndex = 0)
	{
		m_Process.Play(createData, m_DynamicID, startStepIndex);
	}

	private void OnCreateEEPBehavior(int aoiSID, int eepID)
	{
		if (aoiSID != m_AOIItemSID || eepID != m_EepID)
		{
			MJLog.LogError("AOI创建错误回调了 {0} {1} {2} {3}", aoiSID, m_AOIItemSID, eepID, m_EepID, ELogModule.EEP);
		}
		else
		{
			InternalCreateEEPBehavior();
		}
	}

	private void OnDestroyEEPBehavior(int aoiSID, int eepID)
	{
		if (aoiSID != m_AOIItemSID || eepID != m_EepID)
		{
			MJLog.LogError("AOI销毁错误回调了 {0} {1} {2} {3}", aoiSID, m_AOIItemSID, eepID, m_EepID, ELogModule.EEP);
		}
		else
		{
			InternalDestroyEEPBehavior();
		}
	}

	private void OnConditionChange(int conditionID)
	{
		if (AzurWorld.ConditionMgr.CheckCond(conditionID))
		{
			CreatePoint();
		}
		else
		{
			RemovePoint();
		}
	}

	private void OnTriggerEnter()
	{
		m_EEPStatus = EEPStatus.Trigger;
		if (m_Process.GetStatus() == EEPProcess.EProcessStatus.None)
		{
			PlayProcess(GetStartStepIndex());
			m_EEPStatus = EEPStatus.Running;
		}
	}

	private int GetStartStepIndex()
	{
		EEPData eventData = StoreManager.GetStore<EEPStore>().GetEventData(m_EepID);
		if (eventData == null)
		{
			MJLog.LogError("获取服务器数据失败，默认eep流程从头开始，eep id: {0}", m_EepID, ELogModule.EEP);
			return 0;
		}
		if (createData.jumpStep > 0 && eventData.step >= createData.jumpStep)
		{
			return createData.jumpStep - 1;
		}
		return 0;
	}
}
