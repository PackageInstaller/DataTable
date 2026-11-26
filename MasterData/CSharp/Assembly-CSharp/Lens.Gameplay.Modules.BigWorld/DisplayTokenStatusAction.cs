using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public sealed class DisplayTokenStatusAction : BattleDebugAction
{
	public DisplayTokenStatusAction()
	{
		Group = "Preview";
		SaveKey = "BattleDebug_DisplayAnimationFrameStatus";
		DisplayName = "显示Token分配";
		ShortCut = KeyCode.F1;
		OnActiveUpdate = Update;
		OnActiveChanged = SetActive;
		extraPanelProvider = VisualizeDebugManager.GetTextProvider();
		extraPanelProvider.SetTitle("Token");
	}

	private void SetActive(bool active)
	{
	}

	private void Update(float dt)
	{
		foreach (AttackTokenManager.TokenRequest value in AttackTokenManager.GetUsedTokens(ETokenType.Attack).Values)
		{
			AliveData aliveData = value.entity.GetEntity<AliveEntity>()?.data;
			if (aliveData != null)
			{
				Vector3 position = aliveData.transform.position;
				float radius = 0.8f;
				Quaternion rotation = aliveData.transform.rotation;
				Vector3 center = position + new Vector3(0f, aliveData.collisionProperty.height / 2, 0f);
				Vector3 position2 = position + new Vector3(0f, aliveData.collisionProperty.height + 1f, 0f);
				VisualizeDebugManager.DrawCircle(center, rotation, radius, 24, Color.red);
				int requestTokenValue = value.requestTokenValue;
				VisualizeDebugManager.DrawString3D(position2, rotation, "A:" + requestTokenValue, Color.red, 1.5f);
			}
		}
		BuildText();
	}

	private void BuildText()
	{
		int num = 0;
		foreach (EntityHandle allEntity in EntityManager.GetAllEntities())
		{
			if (allEntity.entity is AliveEntity aliveEntity && aliveEntity.data.aiProperty.hasAttackToken)
			{
				num += Mathf.FloorToInt(aliveEntity.data.aliveProperty.GetBattlePropertyCurrentValue(114));
			}
		}
		int num2 = AttackTokenManager.GetTokenValue(ETokenType.MeleeSkill);
		int num3 = AttackTokenManager.GetTokenValue(ETokenType.NonMeleeSkill);
		int num4 = AttackTokenManager.GetTokenValue(ETokenType.TotalSkill);
		int num5 = AttackTokenManager.GetTokenValue(ETokenType.BossSkill);
		extraPanelProvider.SetText(string.Format("{0}: {1}/{2}\n", BeautifyText(Color.yellow, "进攻Token"), num, BattleConfigManager.Data.aiDefaultMaximumAttackToken) + "\n" + $"剩余技能Token(近/远/总):  {num2}/{num3}/{num4}\n" + $"使用技能Token(近/远/总)：{BattleConfigManager.Data.aiDefaultMaximumMeleeSkillToken - num2}/{BattleConfigManager.Data.aiDefaultMaximumNonMeleeSkillToken - num3}/{BattleConfigManager.Data.aiDefaultMaximumTotalSkillToken - num4}\n" + $"技能Token回复速度：{BattleConfigManager.Data.aiSkillTokenRecoverSpeed} 秒/点\n" + $"剩余Boos类技能Token:  {num5}\n" + $"Boss类技能Token回复速度：{BattleConfigManager.Data.aiBossSkillTokenRecoverSpeed} 秒/点\n" + $"Boss类技能Token回复比例：{BattleConfigManager.Data.aiBossSkillTokenRecoverPercent}\n");
	}

	private string BeautifyText(Color color, string text)
	{
		string text2 = ColorUtility.ToHtmlStringRGB(color);
		return "<color=#" + text2 + ">" + text + "</color>";
	}
}
