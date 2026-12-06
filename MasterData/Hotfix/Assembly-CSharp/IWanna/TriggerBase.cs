using System;
using UnityEngine;

namespace IWanna;

[Serializable]
public abstract class TriggerBase
{
	[NonSerialized]
	public TriggerMono BindMono;

	[JDIMOFDFJIA]
	[SerializeField]
	protected uint triggerId;

	[SerializeReference]
	public TriggerEventBase mEvent = new TriggerEventBase();

	protected IGLBBNGNMDB mStatus = IGLBBNGNMDB.Suspend;

	public bool multiTriggerTimes;

	public int triggerTimes = 1;

	public bool alwaysTrigger;

	private int mRuntimeTriggerTimes;

	public uint Id => triggerId;

	public abstract HFHNMKGMMKO Type { get; }

	protected abstract IGLBBNGNMDB HPEMFOAJBLD();

	public bool KELAGKMBLLE()
	{
		return mStatus == IGLBBNGNMDB.Complete;
	}

	public bool GFFJNBAPCPI()
	{
		if (multiTriggerTimes)
		{
			if (alwaysTrigger)
			{
				return false;
			}
			if (mRuntimeTriggerTimes < triggerTimes)
			{
				return false;
			}
			return true;
		}
		return mStatus == IGLBBNGNMDB.Complete;
	}

	public void CNMIIGPMJFL()
	{
		mRuntimeTriggerTimes = 0;
		JKJBCNLGGBC();
	}

	public IGLBBNGNMDB DGFCIHCNDKP()
	{
		mStatus = HPEMFOAJBLD();
		return mStatus;
	}

	public virtual void FKBEHNIDJED()
	{
	}

	protected virtual void EPAEMFLAKDN()
	{
	}

	public virtual void LPGHBBNLIFA()
	{
	}

	public void IBNGOMEDHEE()
	{
		mRuntimeTriggerTimes++;
	}

	public void JKJBCNLGGBC()
	{
		mStatus = IGLBBNGNMDB.Suspend;
		EPAEMFLAKDN();
		mEvent.GGMBBFPLMHH();
	}

	public bool PKDGPAJBEAC()
	{
		return mStatus == IGLBBNGNMDB.Running;
	}

	protected IGLBBNGNMDB CEIFFJFKOJH()
	{
		if (mEvent == null)
		{
			return IGLBBNGNMDB.Complete;
		}
		if (mStatus == IGLBBNGNMDB.Suspend && !mEvent.FGGCKKMAGNO())
		{
			return IGLBBNGNMDB.Complete;
		}
		if (!mEvent.DGFCIHCNDKP())
		{
			return IGLBBNGNMDB.Running;
		}
		return IGLBBNGNMDB.Complete;
	}
}
