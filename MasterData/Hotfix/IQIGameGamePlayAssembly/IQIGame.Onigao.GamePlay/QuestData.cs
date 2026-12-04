using IQIGame.Onigao.Framework;
using NetProtocol.Enum;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class QuestData : IReusableClass
{
	public QuestStatus status;

	public int parentCid;

	public int rewardPhase;

	public int cid { get; private set; }

	public int progress { get; private set; }

	public long createTime { get; private set; }

	public uint MaxStore => 100u;

	public QuestData Sync(QuestPOD pod)
	{
		cid = pod.cid;
		progress = pod.progress;
		createTime = pod.createTime;
		status = pod.status;
		parentCid = pod.parentCid;
		rewardPhase = pod.rewardPhase;
		return this;
	}

	public void Clear()
	{
		cid = 0;
		progress = 0;
		createTime = 0L;
		status = QuestStatus.Accepted;
		parentCid = 0;
		rewardPhase = 0;
	}

	public void OnReset()
	{
		Clear();
	}

	public void Put2Pool()
	{
		ClassPool.Put(this);
	}

	public static QuestData NewFromPool()
	{
		return ClassPool.Get<QuestData>();
	}

	public static QuestData ConvertFromPOD(QuestPOD pod)
	{
		if (pod == null)
		{
			return null;
		}
		return NewFromPool().Sync(pod);
	}
}
