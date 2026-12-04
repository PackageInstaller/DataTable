using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Game;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class BattleRenderBubbleController : BattleRenderBaseController
{
	private UIBattleSkillCvPop _skillPop;

	private UIBattleHeroInCvPop _heroInPop;

	private AudioPlayback _playback;

	private int _restartVersion;

	private List<UnitView> _bubbleUnitInRound = new List<UnitView>();

	public void ShowBubble(int cid, UnitView unit)
	{
		CfgBattleBubble cfgBattleBubble = TableCenter.battleBubble.Get(cid);
		switch ((EBattleBubbleType)cfgBattleBubble.Type)
		{
		case EBattleBubbleType.Bubble:
			unit.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent)?.ShowBubble(cid);
			break;
		case EBattleBubbleType.EnterBattle:
			ShowHeroInPop(cfgBattleBubble, unit, _restartVersion).Forget();
			break;
		case EBattleBubbleType.TryCastSkill:
			ShowSkillPop(cfgBattleBubble, unit, _restartVersion).Forget();
			break;
		case EBattleBubbleType.Turn:
			if (!_bubbleUnitInRound.Contains(unit))
			{
				_bubbleUnitInRound.Add(unit);
				ShowSkillPop(cfgBattleBubble, unit, _restartVersion).Forget();
			}
			break;
		}
	}

	public void ClearBubbleInRound()
	{
		_bubbleUnitInRound.Clear();
	}

	protected override void OnBeforeRestart(BattleEnterPOD result)
	{
		_restartVersion++;
		_bubbleUnitInRound.Clear();
		_skillPop = null;
		_heroInPop = null;
		ManagerCenter.UI.CloseWindow<UIBattleSkillCvPop>();
		ManagerCenter.UI.CloseWindow<UIBattleHeroInCvPop>();
		_playback?.Stop();
		_playback = null;
	}

	private async UniTaskVoid ShowSkillPop(CfgBattleBubble config, UnitView unit, int restartVersion)
	{
		if (unit.unitType != EUnitType.Hero)
		{
			return;
		}
		if (_heroInPop != null)
		{
			_heroInPop.Close();
			_heroInPop = null;
		}
		_skillPop = ManagerCenter.UI.GetEntityUI<UIBattleSkillCvPop>();
		if (_skillPop == null)
		{
			await ManagerCenter.UI.ShowWindowAsync<UIBattleSkillCvPop>();
			if (restartVersion != _restartVersion)
			{
				return;
			}
			_skillPop = ManagerCenter.UI.GetEntityUI<UIBattleSkillCvPop>();
		}
		if (_skillPop != null)
		{
			_skillPop.Show(config, unit).Forget();
			if (config.AudioID > 0)
			{
				PlayAudio(config.AudioID).Forget();
			}
		}
	}

	private async UniTaskVoid ShowHeroInPop(CfgBattleBubble config, UnitView unit, int restartVersion)
	{
		if (unit.unitType != EUnitType.Hero)
		{
			return;
		}
		if (_skillPop != null)
		{
			_skillPop.Close();
			_skillPop = null;
		}
		_heroInPop = ManagerCenter.UI.GetEntityUI<UIBattleHeroInCvPop>();
		if (_heroInPop == null)
		{
			await ManagerCenter.UI.ShowWindowAsync<UIBattleHeroInCvPop>();
			if (restartVersion != _restartVersion)
			{
				return;
			}
			_heroInPop = ManagerCenter.UI.GetEntityUI<UIBattleHeroInCvPop>();
		}
		if (_heroInPop != null)
		{
			_heroInPop.Show(config, unit).Forget();
			if (config.AudioID > 0)
			{
				PlayAudio(config.AudioID).Forget();
			}
		}
	}

	private async UniTaskVoid PlayAudio(int audioCid)
	{
		if (_playback != null)
		{
			_playback.Stop();
			_playback = null;
		}
		_playback = ManagerCenter.Audio.PlayAudioById(audioCid);
		await _playback.ToUniTask();
		_playback = null;
	}
}
