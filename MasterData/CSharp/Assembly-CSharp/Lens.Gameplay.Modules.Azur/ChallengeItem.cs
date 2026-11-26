using System.Text;
using Azur.Gameplay.Log;
using Lens.Framework;

namespace Lens.Gameplay.Modules.Azur;

public abstract class ChallengeItem : IClass
{
	public int Id;

	public EChallengeTargetItemType Type;

	public EItemGroup itemGroup;

	protected EChallengeStatus m_Status;

	public EChallengeStatus Status => m_Status;

	public virtual string singleTextContent { get; protected set; }

	public virtual StringBuilder singleTextBuilder => null;

	public virtual bool skipCompleteUIAnim { get; set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public abstract bool IsComplete();

	public abstract bool IsFail();

	public abstract void Init(IChallengeItemInitData data);

	public abstract void RefreshData(IChallengeItemUpdateData data);

	public void OnReset()
	{
		Id = 0;
		singleTextContent = null;
		itemGroup = EItemGroup.Main;
		skipCompleteUIAnim = false;
		OnDispose();
	}

	protected abstract void OnDispose();

	public void UpdateStatus(EChallengeStatus status)
	{
		m_Status = status;
	}
}
public abstract class ChallengeItem<TInit, TUpdate> : ChallengeItem where TInit : IChallengeItemInitData where TUpdate : IChallengeItemUpdateData
{
	public override void Init(IChallengeItemInitData data)
	{
		if (!(data is TInit data2))
		{
			MJLog.LogError("[ChallengeItem][OnInit] 类型不匹配 expect:{0} actual:{1}", typeof(TInit).Name, data?.GetType().Name, ELogModule.ChallengeTarget);
		}
		else
		{
			OnInit(data2);
		}
	}

	public override void RefreshData(IChallengeItemUpdateData data)
	{
		if (data == null)
		{
			MJLog.LogError("[ChallengeItem][RefreshData] 数据非法 id:{0}", Id, ELogModule.ChallengeTarget);
		}
		else if (!(data is TUpdate data2))
		{
			MJLog.LogError("[ChallengeItem][OnRefreshData] 类型不匹配 expect:{0} actual:{1}", typeof(TUpdate).Name, data?.GetType().Name, ELogModule.ChallengeTarget);
		}
		else
		{
			OnRefreshData(data2);
		}
	}

	protected abstract void OnInit(TInit data);

	protected abstract void OnRefreshData(TUpdate data);
}
