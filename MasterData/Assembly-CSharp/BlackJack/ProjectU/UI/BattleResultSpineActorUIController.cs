using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleResultSpineActorUIController : UIControllerBase
{
	[AutoBind("./Char", AutoBindAttribute.InitState.NotInit, false)]
	private FlatActorWrap m_flatActorWrap;

	[AutoBind("./Char/Image", AutoBindAttribute.InitState.NotInit, false)]
	private FlatActor m_imageActor;

	[AutoBind("./ResultPanel/DialogGroup/BGImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_wordText;

	[AutoBind("./ResultPanel/DialogGroup/BGImage", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_wordRoot;

	private string m_animName;

	private string m_voiceName;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_flatActorWrap.Init(m_imageActor);
	}

	public void Play()
	{
		if (!string.IsNullOrEmpty(m_animName))
		{
			m_flatActorWrap.Play(m_animName, 0.2f);
		}
		if (!string.IsNullOrEmpty(m_voiceName))
		{
			AudioPlayUtility.PlaySoundIndependently(m_voiceName);
		}
	}

	public void UpdateView(BattleResultDataCollection p1, int p2)
	{
		if (p2 > 0)
		{
			m_flatActorWrap.SetSkinedActor(p2, EFlatActorRootType.Result);
			ConfigDataCharacterPerformanceInfo configDataCharacterPerformanceInfo = null;
			IStaticActor staticActor = GameStaticVar.gamePlayer._0024snD(p2);
			if (staticActor != null)
			{
				ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p2);
				if (configDataCharacterInfo != null)
				{
					ConfigDataCharacterShowInfo characterShowInfo = configDataCharacterInfo.GetCharacterShowInfo(staticActor._0024JJC());
					if (characterShowInfo != null)
					{
						int resultPerfermanceId = characterShowInfo.ResultPerfermanceId;
						ConfigDataPerformanceInfo configDataPerformanceInfo = ConfigDataLoader.Instance.GetConfigDataPerformanceInfo(resultPerfermanceId);
						if (configDataPerformanceInfo != null && configDataPerformanceInfo.CharacterPerformances_ID.Count > 0)
						{
							int index = Random.Range(0, configDataPerformanceInfo.CharacterPerformances_ID.Count);
							configDataCharacterPerformanceInfo = ConfigDataLoader.Instance.GetConfigDataCharacterPerformanceInfo(configDataPerformanceInfo.CharacterPerformances_ID.get_Item(index));
						}
					}
				}
			}
			if (configDataCharacterPerformanceInfo != null)
			{
				m_wordRoot.SetActiveSafely(p2: true);
				m_wordText.text = ConfigDataUtils._0024Shb(configDataCharacterPerformanceInfo.WordStrKey);
				m_animName = configDataCharacterPerformanceInfo.Animation;
				m_voiceName = configDataCharacterPerformanceInfo.Voice;
			}
			else
			{
				m_wordRoot.SetActiveSafely(p2: false);
			}
		}
		else
		{
			m_wordRoot.SetActiveSafely(p2: false);
			m_flatActorWrap.SetActiveSafely(p2: false);
		}
	}
}
