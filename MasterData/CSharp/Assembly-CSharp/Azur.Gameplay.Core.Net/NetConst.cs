using System.Collections.Generic;
using Protocal.ProtoID;

namespace Azur.Gameplay.Core.Net;

public static class NetConst
{
	public static readonly HashSet<CSProtoIDType> ErrorCodeTriggerWhiteMsg = new HashSet<CSProtoIDType>
	{
		CSProtoIDType.CSProtoEnterGame,
		CSProtoIDType.CSProtoEnterWorldMap,
		CSProtoIDType.CSProtoRetrun2Login,
		CSProtoIDType.CSProtoKickOffline,
		CSProtoIDType.CSProtoOpFriend,
		CSProtoIDType.CSProtoChangeFriendRemark,
		CSProtoIDType.CSProtoUseItem,
		CSProtoIDType.CSProtoChatWorldJoin,
		CSProtoIDType.CSProtoAddChat,
		CSProtoIDType.CSProtoFriendRecommend,
		CSProtoIDType.CSProtoChangeName,
		CSProtoIDType.CSProtoChangeSign,
		CSProtoIDType.CSProtoPetChangeName,
		CSProtoIDType.CSProtoChangeGroupName,
		CSProtoIDType.CSProtoProductCancel,
		CSProtoIDType.CSProtoProductFinish,
		CSProtoIDType.CSProtoHomeDormChangeName,
		CSProtoIDType.CSProtoWorldMapMarkAdd,
		CSProtoIDType.CSProtoKickOutMatchTeam,
		CSProtoIDType.CSProtoLeaveMatchTeam,
		CSProtoIDType.CSProtoReplyInviteJoin,
		CSProtoIDType.CSProtoWorldEventTrigger,
		CSProtoIDType.CSProtoFieldHarvest,
		CSProtoIDType.CSProtoFieldPlant,
		CSProtoIDType.CSProtoRanchPetAutoGetReward,
		CSProtoIDType.CSProtoDayWeatherSync,
		CSProtoIDType.CSProtoFightOutTime,
		CSProtoIDType.CSProtoClientBehaviourRecord,
		CSProtoIDType.CSProtoTaskRandomArea,
		CSProtoIDType.CSProtoWorldMapActiveBehavior,
		CSProtoIDType.CSProtoWorldObjDiscovery,
		CSProtoIDType.CSProtoWorldObjEnemyInfo,
		CSProtoIDType.CSProtoWorldTimeSync,
		CSProtoIDType.CSProtoGamePause,
		CSProtoIDType.CSProtoPlayableFinish,
		CSProtoIDType.CSProtoPlayableStep,
		CSProtoIDType.CSProtoPopperPartyGetSettlement,
		CSProtoIDType.CSProtoSendErrCodeV2
	};
}
