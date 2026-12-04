using System.Collections.Generic;
using ProtoObject;

namespace Model;

public class BattleUserData
{
	public UserBaseSimpleShow userData;

	public bool isOwner;

	public int camp;

	public bool isAi;

	public int mainRoleId;

	public TroopMemberInfo[] roles;

	public int[] bdIds;

	public bool isLike;

	public bool isApply;

	public bool isReport;

	public int likes;

	public bool isMvp;

	public int score;

	public int grade;

	public int killNum;

	public int deaths;

	public int assists;

	public Dictionary<int, long> battleStatistic;

	public Dictionary<int, long> userStatistic;
}
