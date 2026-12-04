#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class GameBattleAudioComponentSerializer : ComponentSerializer<GameBattleAudioComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.InitRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 30;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		string text = lhs.ReadString();
		string text2 = rhs.ReadString();
		flag = flag && text.Equals(text2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, text, text2);
			return flag;
		}
		string text3 = lhs.ReadString();
		string text4 = rhs.ReadString();
		flag = flag && text3.Equals(text4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, text3, text4);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		GameBattleAudioComponent gameBattleAudioComponent = ComponentSerializer<GameBattleAudioComponent>.Cast(lhs);
		GameBattleAudioComponent gameBattleAudioComponent2 = ComponentSerializer<GameBattleAudioComponent>.Cast(rhs);
		if (gameBattleAudioComponent == null || gameBattleAudioComponent2 == null)
		{
			return false;
		}
		bool flag = true && gameBattleAudioComponent.bgmName.Equals(gameBattleAudioComponent2.bgmName);
		if (!flag)
		{
			return flag;
		}
		return flag && gameBattleAudioComponent.ambName.Equals(gameBattleAudioComponent2.ambName);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		GameBattleAudioComponent gameBattleAudioComponent = ComponentSerializer<GameBattleAudioComponent>.Cast(from);
		GameBattleAudioComponent gameBattleAudioComponent2 = ComponentSerializer<GameBattleAudioComponent>.Cast(to);
		if (gameBattleAudioComponent != null && gameBattleAudioComponent2 != null)
		{
			gameBattleAudioComponent2.bgmName = gameBattleAudioComponent.bgmName;
			gameBattleAudioComponent2.ambName = gameBattleAudioComponent.ambName;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		GameBattleAudioComponent gameBattleAudioComponent = ComponentSerializer<GameBattleAudioComponent>.Cast(component);
		if (gameBattleAudioComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddString(gameBattleAudioComponent.bgmName);
			stream.AddString(gameBattleAudioComponent.ambName);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool result = false;
		GameBattleAudioComponent gameBattleAudioComponent = ComponentSerializer<GameBattleAudioComponent>.Cast(component);
		if (gameBattleAudioComponent == null)
		{
			return result;
		}
		stream.BeginReadComponent(1);
		if (flag)
		{
			gameBattleAudioComponent.bgmName = stream.ReadString();
		}
		else
		{
			gameBattleAudioComponent.bgmName = stream.ReadString();
		}
		if (flag)
		{
			gameBattleAudioComponent.ambName = stream.ReadString();
		}
		else
		{
			gameBattleAudioComponent.ambName = stream.ReadString();
		}
		stream.EndReadComponent();
		return result;
	}
}
