using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Lens.Framework.Core;

namespace Lens.Gameplay.Modules.BigWorld;

public class AttackTokenManager : Singleton<AttackTokenManager>
{
	public struct TokenRequest
	{
		public EntityHandle entity;

		public int requestTokenValue;

		public OnRequestToken callback;

		public int skillPriority;
	}

	public delegate void OnRequestToken(TokenResponse response);

	private delegate bool PriorityCompare(EntityHandle self, EntityHandle other);

	private Dictionary<int, float> m_tokens = new Dictionary<int, float>();

	private Dictionary<int, List<TokenRequest>> m_allTokenRequest = new Dictionary<int, List<TokenRequest>>();

	private Dictionary<int, Dictionary<int, TokenRequest>> m_usedToken = new Dictionary<int, Dictionary<int, TokenRequest>>(4);

	private int m_skillTokenIndex;

	private float attackTokenRefreshCounter;

	private readonly LiteTimer timer = new LiteTimer();

	private PriorityCompare _sortByPriorityCompare;

	private PriorityCompare sortByPriorityCompare
	{
		get
		{
			if (_sortByPriorityCompare == null)
			{
				_sortByPriorityCompare = ProcessSkillTokenRequestComparePriority;
			}
			return _sortByPriorityCompare;
		}
	}

	public override void Initialize(Options options = null)
	{
		base.Initialize(options);
		m_skillTokenIndex = 0;
		attackTokenRefreshCounter = 0f;
	}

	public override void Start()
	{
		m_tokens.set_Item(4, (float)BattleConfigManager.Data.aiDefaultMaximumAttackToken);
		m_tokens.set_Item(1, (float)BattleConfigManager.Data.aiDefaultMaximumMeleeSkillToken);
		m_tokens.set_Item(2, (float)BattleConfigManager.Data.aiDefaultMaximumNonMeleeSkillToken);
		m_tokens.set_Item(5, (float)BattleConfigManager.Data.aiDefaultMaximumTotalSkillToken);
		m_tokens.set_Item(3, (float)BattleConfigManager.Data.aiDefaultMaximumBossSkillToken);
		m_allTokenRequest.set_Item(4, new List<TokenRequest>(16));
		m_allTokenRequest.set_Item(1, new List<TokenRequest>(16));
		m_allTokenRequest.set_Item(2, new List<TokenRequest>(16));
		m_allTokenRequest.set_Item(3, new List<TokenRequest>(16));
		m_usedToken.set_Item(4, new Dictionary<int, TokenRequest>(16));
		m_usedToken.set_Item(1, new Dictionary<int, TokenRequest>(16));
		m_usedToken.set_Item(2, new Dictionary<int, TokenRequest>(16));
		m_usedToken.set_Item(3, new Dictionary<int, TokenRequest>(16));
	}

	public static void StartBattleInitilizeSkillToken()
	{
		if (Singleton<AttackTokenManager>.p_instance != null)
		{
			Singleton<AttackTokenManager>.p_instance.m_tokens.set_Item(1, (float)BattleConfigManager.Data.aiStartBattleDefaultMeleeSkillToken);
			Singleton<AttackTokenManager>.p_instance.m_tokens.set_Item(2, (float)BattleConfigManager.Data.aiStartBattleDefaultNonMeleeSkillToken);
			Singleton<AttackTokenManager>.p_instance.m_tokens.set_Item(5, (float)BattleConfigManager.Data.aiDefaultMaximumTotalSkillToken);
			Singleton<AttackTokenManager>.p_instance.m_tokens.set_Item(3, (float)BattleConfigManager.Data.aiStartBattleDefaultBossSkillToken);
		}
	}

	public void RecoverBossSkillTokenByPercent(int token)
	{
		Dictionary<int, float> tokens = m_tokens;
		tokens.set_Item(3, (float)(tokens.get_Item(3) + MyMath.Min(BattleConfigManager.Data.aiDefaultMaximumBossSkillToken, BattleConfigManager.Data.aiBossSkillTokenRecoverPercent * (float)token)));
	}

	public override void ExitGame()
	{
		base.ExitGame();
		m_tokens.set_Item(4, (float)BattleConfigManager.Data.aiDefaultMaximumAttackToken);
		m_tokens.set_Item(1, (float)BattleConfigManager.Data.aiDefaultMaximumMeleeSkillToken);
		m_tokens.set_Item(2, (float)BattleConfigManager.Data.aiDefaultMaximumNonMeleeSkillToken);
		m_tokens.set_Item(5, (float)BattleConfigManager.Data.aiDefaultMaximumTotalSkillToken);
		m_tokens.set_Item(3, (float)BattleConfigManager.Data.aiDefaultMaximumBossSkillToken);
		Singleton<AttackTokenManager>.p_instance.m_tokens.set_Item(1, (float)BattleConfigManager.Data.aiStartBattleDefaultMeleeSkillToken);
		Singleton<AttackTokenManager>.p_instance.m_tokens.set_Item(2, (float)BattleConfigManager.Data.aiStartBattleDefaultNonMeleeSkillToken);
		Singleton<AttackTokenManager>.p_instance.m_tokens.set_Item(3, (float)BattleConfigManager.Data.aiStartBattleDefaultBossSkillToken);
		foreach (KeyValuePair<int, List<TokenRequest>> item in m_allTokenRequest)
		{
			item.Value.Clear();
		}
		foreach (KeyValuePair<int, Dictionary<int, TokenRequest>> item2 in m_usedToken)
		{
			item2.Value.Clear();
		}
		m_skillTokenIndex = 0;
		attackTokenRefreshCounter = 0f;
	}

	public override void Update()
	{
		timer.Update(TimeManager.globalTimeAsDouble);
		base.Update();
		if (!(BattleConfigManager.Data == null))
		{
			float num = timer.deltaTime * TimeManager.localTimeScale / BattleConfigManager.Data.aiSkillTokenRecoverSpeed;
			Dictionary<int, float> tokens = m_tokens;
			tokens.set_Item(1, (float)(tokens.get_Item(1) + MyMath.Min(BattleConfigManager.Data.aiDefaultMaximumMeleeSkillToken, num)));
			tokens = m_tokens;
			tokens.set_Item(2, (float)(tokens.get_Item(2) + MyMath.Min(BattleConfigManager.Data.aiDefaultMaximumNonMeleeSkillToken, num)));
			tokens = m_tokens;
			tokens.set_Item(5, (float)(tokens.get_Item(5) + MyMath.Min(BattleConfigManager.Data.aiDefaultMaximumTotalSkillToken, num)));
			num = timer.deltaTime * TimeManager.localTimeScale / BattleConfigManager.Data.aiBossSkillTokenRecoverSpeed;
			tokens = m_tokens;
			tokens.set_Item(3, (float)(tokens.get_Item(3) + MyMath.Min(BattleConfigManager.Data.aiDefaultMaximumBossSkillToken, num)));
			m_tokens.set_Item(1, (float)MyMath.Min(BattleConfigManager.Data.aiDefaultMaximumMeleeSkillToken, m_tokens.get_Item(1)));
			m_tokens.set_Item(2, (float)MyMath.Min(BattleConfigManager.Data.aiDefaultMaximumNonMeleeSkillToken, m_tokens.get_Item(2)));
			m_tokens.set_Item(5, (float)MyMath.Min(BattleConfigManager.Data.aiDefaultMaximumTotalSkillToken, m_tokens.get_Item(5)));
			m_tokens.set_Item(3, (float)MyMath.Min(BattleConfigManager.Data.aiDefaultMaximumBossSkillToken, m_tokens.get_Item(3)));
			ProcessAttackTokenRequest();
			ProcessSkillTokenRequest();
		}
	}

	public static Dictionary<int, TokenRequest> GetUsedTokens(ETokenType tokenType)
	{
		if (Singleton<AttackTokenManager>.p_instance == null)
		{
			return null;
		}
		if (Singleton<AttackTokenManager>.p_instance.m_usedToken.ContainsKey((int)tokenType))
		{
			return Singleton<AttackTokenManager>.p_instance.m_usedToken.get_Item((int)tokenType);
		}
		return null;
	}

	public static MyFloat GetTokenValue(ETokenType tokenType)
	{
		if (Singleton<AttackTokenManager>.p_instance == null)
		{
			return 0;
		}
		if (Singleton<AttackTokenManager>.p_instance.m_tokens.ContainsKey((int)tokenType))
		{
			return Singleton<AttackTokenManager>.p_instance.m_tokens.get_Item((int)tokenType);
		}
		return 0;
	}

	public static void RequestToken(EntityHandle self, ETokenType tokenType, int tokenValue, OnRequestToken callback)
	{
		Singleton<AttackTokenManager>.p_instance.m_allTokenRequest.get_Item((int)tokenType).Add(new TokenRequest
		{
			entity = self,
			callback = callback,
			requestTokenValue = tokenValue,
			skillPriority = CalculateSkillTokenRequestPriority(self)
		});
	}

	private void ProcessAttackTokenRequest()
	{
		attackTokenRefreshCounter -= timer.deltaTime;
		if (attackTokenRefreshCounter >= 0f)
		{
			return;
		}
		List<TokenRequest> list = m_allTokenRequest.get_Item(4);
		if (list.Count == 0)
		{
			return;
		}
		if (attackTokenRefreshCounter < 0f)
		{
			attackTokenRefreshCounter = BattleConfigManager.Data.aiAttackTokenRefreshInterval;
		}
		SortByPriority(list, ProcessAttackTokenRequestComparePriority);
		int num = CountAffordableTokenCount(list, ETokenType.Attack);
		for (int i = 0; i < list.Count; i++)
		{
			TokenRequest value = list.get_Item(i);
			EntityHandle entity = value.entity;
			bool flag = Singleton<AttackTokenManager>.p_instance.m_usedToken.get_Item(4).ContainsKey(entity.entity.data.entityId);
			if (i < num)
			{
				if (!flag)
				{
					Singleton<AttackTokenManager>.p_instance.m_usedToken.get_Item(4).set_Item(entity.entity.data.entityId, value);
				}
			}
			else if (flag)
			{
				Singleton<AttackTokenManager>.p_instance.m_usedToken.get_Item(4).Remove(entity.entity.data.entityId);
			}
			value.callback?.Invoke(new TokenResponse
			{
				result = (i < num)
			});
		}
	}

	private void ProcessSkillTokenRequest()
	{
		List<TokenRequest> list = m_allTokenRequest.get_Item(1);
		float num = 0f;
		int count = 0;
		if (list.Count > 0)
		{
			num = MyMath.Min(m_tokens.get_Item(1), m_tokens.get_Item(5));
			if (num > 0f)
			{
				count = MyMath.Min(SortSkillTokenPriorityList(list, num) + 1, list.Count);
			}
			HandleSkillTokenRequest(ETokenType.MeleeSkill, list, count);
		}
		list = m_allTokenRequest.get_Item(2);
		if (list.Count > 0)
		{
			num = MyMath.Min(m_tokens.get_Item(2), m_tokens.get_Item(5));
			count = 0;
			if (num > 0f)
			{
				count = MyMath.Min(SortSkillTokenPriorityList(list, num) + 1, list.Count);
			}
			HandleSkillTokenRequest(ETokenType.NonMeleeSkill, list, count);
		}
		list = m_allTokenRequest.get_Item(3);
		if (list.Count > 0)
		{
			count = MyMath.Min(SortSkillTokenPriorityList(list, m_tokens.get_Item(3)), list.Count);
			HandleSkillTokenRequest(ETokenType.BossSkill, list, count);
		}
	}

	private bool ProcessAttackTokenRequestComparePriority(EntityHandle self, EntityHandle other)
	{
		int num = 0;
		int num2 = 0;
		if (self.entity.data is MonsterData monsterData)
		{
			if (monsterData.monsterType == EMonsterType.BOSS)
			{
				num |= 8;
			}
			else if (monsterData.monsterType == EMonsterType.Elite)
			{
				num |= 4;
			}
			else if (monsterData.monsterType == EMonsterType.Normal)
			{
				num |= 2;
			}
		}
		if (other.entity.data is MonsterData monsterData2)
		{
			if (monsterData2.monsterType == EMonsterType.BOSS)
			{
				num2 |= 8;
			}
			else if (monsterData2.monsterType == EMonsterType.Elite)
			{
				num2 |= 4;
			}
			else if (monsterData2.monsterType == EMonsterType.Normal)
			{
				num2 |= 2;
			}
		}
		if (num == num2)
		{
			AliveEntity entity = self.GetEntity<AliveEntity>();
			AliveEntity entity2 = other.GetEntity<AliveEntity>();
			AliveEntity aliveEntity = entity?.data.aiProperty.targetEntity?.GetEntity<AliveEntity>();
			AliveEntity aliveEntity2 = entity2?.data.aiProperty.targetEntity?.GetEntity<AliveEntity>();
			float num3 = ((aliveEntity != null) ? self.CollisionDistanceWith(entity.data.aiProperty.targetEntity) : float.MinValue);
			float num4 = ((aliveEntity2 != null) ? other.CollisionDistanceWith(entity2.data.aiProperty.targetEntity) : float.MinValue);
			return num3 < num4;
		}
		return num > num2;
	}

	private bool ProcessSkillTokenRequestComparePriority(EntityHandle self, EntityHandle other)
	{
		return CalculateSkillTokenRequestPriority(self) >= CalculateSkillTokenRequestPriority(other);
	}

	public static int CalculateSkillTokenRequestPriority(EntityHandle handle)
	{
		int num = 0;
		if (handle.entity.data is MonsterData monsterData)
		{
			if (monsterData.monsterType == EMonsterType.BOSS)
			{
				num |= 0x10;
			}
			else if (monsterData.monsterType == EMonsterType.Elite)
			{
				num |= 8;
			}
			else if (monsterData.monsterType == EMonsterType.Normal)
			{
				num |= 4;
			}
		}
		if (handle.GetEntity<AliveEntity>().data.aiProperty.hasAttackToken)
		{
			num |= 2;
		}
		return num;
	}

	private int CountAffordableTokenCount(List<TokenRequest> orderedList, ETokenType tokenType)
	{
		int num = 0;
		if (tokenType == ETokenType.BossSkill)
		{
			for (int i = 0; i < orderedList.Count; i++)
			{
				num += orderedList.get_Item(i).requestTokenValue;
				if ((float)num > m_tokens.get_Item((int)tokenType))
				{
					return i;
				}
			}
		}
		else
		{
			for (int j = 0; j < orderedList.Count; j++)
			{
				if ((float)num >= m_tokens.get_Item((int)tokenType) && orderedList.get_Item(j).requestTokenValue > 0)
				{
					return j;
				}
				num += orderedList.get_Item(j).requestTokenValue;
			}
		}
		return orderedList.Count;
	}

	private void HandleSkillTokenRequest(ETokenType tokenType, List<TokenRequest> list, int count)
	{
		for (int i = 0; i < list.Count; i++)
		{
			int tokenID = -1;
			if (i < count)
			{
				tokenID = NextSkillTokenIndex();
				m_tokens.get_Item((int)tokenType) -= list.get_Item(i).requestTokenValue;
				if (tokenType == ETokenType.MeleeSkill || tokenType == ETokenType.NonMeleeSkill)
				{
					m_tokens.get_Item(5) -= list.get_Item(i).requestTokenValue;
				}
				if (Macro.log)
				{
					LogManager.Log($"分发Token [{tokenType}] to  [{list.get_Item(i).entity.entity.data.entityId}]-[{list.get_Item(i).entity.entity.data.configName}] : {list.get_Item(i).requestTokenValue}");
				}
			}
			list.get_Item(i).callback?.Invoke(new TokenResponse
			{
				result = (i < count),
				tokenID = tokenID,
				tokenValue = list.get_Item(i).requestTokenValue,
				tokenType = tokenType
			});
		}
		list.Clear();
	}

	private void SortByPriority(List<TokenRequest> requests, PriorityCompare compare)
	{
		for (int i = 0; i < requests.Count; i++)
		{
			for (int j = i + 1; j < requests.Count; j++)
			{
				if (!compare(requests.get_Item(i).entity, requests.get_Item(j).entity))
				{
					int index = i;
					int index2 = j;
					TokenRequest tokenRequest = requests.get_Item(j);
					TokenRequest tokenRequest2 = requests.get_Item(i);
					TokenRequest tokenRequest3;
					requests.set_Item(index, tokenRequest3 = tokenRequest);
					requests.set_Item(index2, tokenRequest3 = tokenRequest2);
				}
			}
		}
	}

	private int SortSkillTokenPriorityList(List<TokenRequest> requests, float token)
	{
		int num = 0;
		int num2 = requests.Count - 1;
		List<TokenRequest> list = AzurCollectionPool<List<TokenRequest>, TokenRequest>.Get();
		List<TokenRequest> list2 = AzurCollectionPool<List<TokenRequest>, TokenRequest>.Get();
		while (num < num2)
		{
			TokenRequest value = requests.get_Item(num);
			int num3 = 0;
			int num4 = 0;
			list.Clear();
			list2.Clear();
			for (int i = num + 1; i <= num2; i++)
			{
				if (value.skillPriority < requests.get_Item(i).skillPriority)
				{
					list.Add(requests.get_Item(i));
					num3 += requests.get_Item(i).requestTokenValue;
					num4++;
				}
				else
				{
					list2.Add(requests.get_Item(i));
				}
			}
			for (int j = num; j < num + num4; j++)
			{
				requests.set_Item(j, list.get_Item(j - num));
			}
			requests.set_Item(num + num4, value);
			for (int k = num + num4 + 1; k <= num2; k++)
			{
				requests.set_Item(k, list2.get_Item(k - num - num4 - 1));
			}
			if ((float)num3 > token)
			{
				if (num4 <= 1)
				{
					AzurCollectionPool<List<TokenRequest>, TokenRequest>.Release(list);
					AzurCollectionPool<List<TokenRequest>, TokenRequest>.Release(list2);
					return num;
				}
				num2 = num + num4 - 1;
				continue;
			}
			if ((float)(num3 + value.requestTokenValue) > token)
			{
				AzurCollectionPool<List<TokenRequest>, TokenRequest>.Release(list);
				AzurCollectionPool<List<TokenRequest>, TokenRequest>.Release(list2);
				return num + num4;
			}
			token -= (float)(num3 + value.requestTokenValue);
			num += num4 + 1;
			if (num <= num2)
			{
				continue;
			}
			AzurCollectionPool<List<TokenRequest>, TokenRequest>.Release(list);
			AzurCollectionPool<List<TokenRequest>, TokenRequest>.Release(list2);
			return num;
		}
		AzurCollectionPool<List<TokenRequest>, TokenRequest>.Release(list);
		AzurCollectionPool<List<TokenRequest>, TokenRequest>.Release(list2);
		if ((float)requests.get_Item(num).requestTokenValue > token)
		{
			return num;
		}
		return num + 1;
	}

	public static int ForceRequestToken(EntityHandle self, ETokenType tokenType, int tokenValue)
	{
		int num = -1;
		num = ((tokenType != ETokenType.Attack) ? Singleton<AttackTokenManager>.p_instance.NextSkillTokenIndex() : self.entity.data.entityId);
		Singleton<AttackTokenManager>.p_instance.m_tokens.get_Item((int)tokenType) -= tokenValue;
		Singleton<AttackTokenManager>.p_instance.m_usedToken.get_Item((int)tokenType).set_Item(num, new TokenRequest
		{
			entity = self,
			callback = null,
			requestTokenValue = tokenValue
		});
		return num;
	}

	public static void CancelRequest(EntityHandle self, ETokenType tokenType)
	{
		List<TokenRequest> list = Singleton<AttackTokenManager>.p_instance.m_allTokenRequest.get_Item((int)tokenType);
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).entity == self)
			{
				if (tokenType == ETokenType.Attack)
				{
					Singleton<AttackTokenManager>.p_instance.m_usedToken.get_Item((int)tokenType).Remove(self.entity.data.entityId);
				}
				list.RemoveAt(i);
				break;
			}
		}
	}

	public static void ReturnToken(int tokenID, ETokenType tokenType)
	{
		if (Singleton<AttackTokenManager>.p_instance.m_usedToken.get_Item((int)tokenType).TryGetValue(tokenID, out var value))
		{
			Singleton<AttackTokenManager>.p_instance.m_tokens.get_Item((int)tokenType) += value.requestTokenValue;
			if (tokenType == ETokenType.MeleeSkill || tokenType == ETokenType.NonMeleeSkill)
			{
				Singleton<AttackTokenManager>.p_instance.m_tokens.get_Item(5) += value.requestTokenValue;
			}
			Singleton<AttackTokenManager>.p_instance.m_usedToken.get_Item((int)tokenType).Remove(tokenID);
		}
	}

	private int NextSkillTokenIndex()
	{
		return m_skillTokenIndex++;
	}
}
