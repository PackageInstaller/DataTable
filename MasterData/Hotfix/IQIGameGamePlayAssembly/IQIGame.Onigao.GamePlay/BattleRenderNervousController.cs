using CfgTable;
using IQIGame.Onigao.Framework;
using LFloatMath.Math;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class BattleRenderNervousController : BattleRenderBaseController
{
	public bool isNervous;

	private int _norBgm;

	private int _nerBgm;

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		if (TryGetTeamHpRate(out var hpRate))
		{
			if (isNervous && hpRate > 0.6f)
			{
				SetNervous(isNervous: false);
			}
			else if (!isNervous && hpRate < 0.5f)
			{
				SetNervous(isNervous: true);
			}
		}
	}

	private bool TryGetTeamHpRate(out float hpRate)
	{
		hpRate = 1f;
		if (ctrl?.data?.teams == null || !ctrl.data.teams.TryGetValue(0, out var value))
		{
			return false;
		}
		LFloat zero = LFloat.zero;
		LFloat zero2 = LFloat.zero;
		for (int i = 0; i < value.units.Count; i++)
		{
			UnitView unitView = value.units.get_Item(i);
			if (unitView != null && !unitView.disposed && unitView.summoner == 0)
			{
				AttributeViewComponent component = unitView.GetComponent<AttributeViewComponent>(ETComponentType.AttributeViewComponent);
				if (component != null)
				{
					zero += component.Get(EAttributeType.Hp);
					zero2 += component.Get(EAttributeType.MaxHp);
				}
			}
		}
		if (zero2 <= LFloat.zero)
		{
			return false;
		}
		hpRate = (zero / zero2).ToFloat();
		return true;
	}

	private void SetNervous(bool isNervous)
	{
		if (this.isNervous != isNervous)
		{
			this.isNervous = isNervous;
			RefreshBgm();
		}
	}

	private void RefreshBgm()
	{
		if (_norBgm > 0 && (_nerBgm == 0 || !isNervous))
		{
			Singleton<BattleManager>.Instance.PlayBgm(_norBgm);
		}
		else if (_nerBgm > 0 && isNervous)
		{
			Singleton<BattleManager>.Instance.PlayBgm(_nerBgm);
		}
	}

	protected override void OnBeforeRestart(BattleEnterPOD result)
	{
		isNervous = false;
		_norBgm = 0;
		_nerBgm = 0;
	}

	public void SetBgmByTeam(BattleTeamViewPOD battleTeam)
	{
		int bgmByMonsterTeam = BattleClientUtil.GetBgmByMonsterTeam(battleTeam);
		if (bgmByMonsterTeam > 0)
		{
			_norBgm = bgmByMonsterTeam;
			_nerBgm = 0;
			RefreshBgm();
		}
		else
		{
			int sceneId = ctrl.sceneCtrl.sceneId;
			CfgBattleScene cfgBattleScene = TableCenter.battleScene.Get(sceneId);
			_norBgm = cfgBattleScene.AudioID;
			_nerBgm = cfgBattleScene.ExciteAudioID;
			RefreshBgm();
		}
	}
}
