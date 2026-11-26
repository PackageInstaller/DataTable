using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.MusicGame;

[CreateAssetMenu(fileName = "music_game_config", menuName = "Gameplay/MusicGameConfig")]
public class MusicGameConfig : ScriptableObject
{
	public float DefaultNoteCreateWindow = 2f;

	public float MissBadThreshold = 0.3f;

	public float BadGoodThreshold = 0.1f;

	public float GoodPerfectThreshold = 0.03f;

	public float SSS_SS = 1f;

	public float SS_S = 0.95f;

	public float S_A = 0.9f;

	public float A_B = 0.85f;

	public float B_C = 0.8f;

	public float C_D = 0.6f;

	public float FeverThreshold = 0.6f;

	public float SingleScorePerfect = 1f;

	public float SingleScoreGood = 0.8f;

	public float SingleScoreNormal = 0.6f;

	public float SingleScoreWrong;

	public float SingleScoreMiss;

	public float SingleScoreLongNoteCombo = 0.5f;

	public float SingleScoreLongNoteComboAddTime = 0.5f;

	public float LagAdjustmentPerLevel = 0.017f;

	public int LagAdjustmentLevelCount = 25;

	public string LagAdjustmentSfxName = "";

	public string LagAdjustmentHintTextKey = "";

	public string SfxSoundGroupName = "";

	public List<MusicGameInputSfxConfig> LeftNoteSfxConfigs = new List<MusicGameInputSfxConfig>();

	public List<MusicGameInputSfxConfig> RightNoteSfxConfigs = new List<MusicGameInputSfxConfig>();

	public List<MusicGameInputSfxConfig> BothNoteSfxConfigs = new List<MusicGameInputSfxConfig>();

	public string LeftPerfectSfxName = "Play_SFX_System_UI_RhythmGame_Perfect";

	public string RightPerfectSfxName = "Play_SFX_System_UI_RhythmGame_Perfect";

	public string BothPerfectSfxName = "Play_SFX_System_UI_RhythmGame_Perfect";

	public string LeftGoodSfxName = "Play_SFX_System_UI_RhythmGame_Good";

	public string RightGoodSfxName = "Play_SFX_System_UI_RhythmGame_Good";

	public string BothGoodSfxName = "Play_SFX_System_UI_RhythmGame_Good";

	public string LeftNormalSfxName = "Play_SFX_System_UI_RhythmGame_Normal";

	public string RightNormalSfxName = "Play_SFX_System_UI_RhythmGame_Normal";

	public string BothNormalSfxName = "Play_SFX_System_UI_RhythmGame_Normal";

	public string LeftWrongSfxName = "Play_SFX_System_UI_RhythmGame_Wrong";

	public string RightWrongSfxName = "Play_SFX_System_UI_RhythmGame_Wrong";

	public string BothWrongSfxName = "Play_SFX_System_UI_RhythmGame_Wrong";

	public string LeftMissSfxName = "Play_SFX_System_UI_RhythmGame_Miss";

	public string RightMissSfxName = "Play_SFX_System_UI_RhythmGame_Miss";

	public string BothMissSfxName = "Play_SFX_System_UI_RhythmGame_Miss";

	public int HappyEffectNeedComboCount = 5;
}
