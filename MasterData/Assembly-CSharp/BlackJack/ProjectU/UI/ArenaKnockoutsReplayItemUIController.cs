using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ArenaKnockoutsReplayItemUIController : UIControllerBase
{
	public ulong m_reportId;

	[AutoBind("./RoundText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_roundText;

	[AutoBind("./HeadFrameGroup/LevelGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./NameGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./ReplayButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_replayButton;

	[AutoBind("./HeadFrameGroup/HeroHeadImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroHeadImage;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void Init()
	{
		m_replayButton.OnClick.RemoveAllListeners();
		m_replayButton.OnClick.AddListener(() =>
		{
			Singleton<EventManager>.Instance._0024BOb(EventID.ArenaKnockouts_WatchBattleReplay, m_reportId);
		});
	}

	public void SetInfo(int p1, int p2, string p3, ulong p4, long p5)
	{
		string arg = p1 switch
		{
			1 => StringTableId.StringTableId_PeakArenaReplayRound1.GetString(), 
			2 => StringTableId.StringTableId_PeakArenaReplayRound2.GetString(), 
			_ => StringTableId.StringTableId_PeakArenaReplayRound3.GetString(), 
		};
		m_roundText.text = string.Format(StringTableId.StringTableId_PeakArenaReplayString.GetString(), arg);
		m_levelText.text = p2.ToString();
		m_nameText.text = p3;
		m_heroHeadImage.sprite = AssetUtility.GetSprite(UIUtility.GetHeadSmallIconNameByHeadIcon(p5));
		m_reportId = p4;
	}
}
