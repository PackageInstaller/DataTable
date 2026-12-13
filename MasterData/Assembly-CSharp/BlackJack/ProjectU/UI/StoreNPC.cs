using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guide;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class StoreNPC
{
	private struct SortPerformanceInfo
	{
		public ConfigDataCharacterPerformanceInfo Cfg;

		public int Order;

		public List<string> FmtParam;
	}

	private List<SortPerformanceInfo> m_characterPerformanceInfoList = new List<SortPerformanceInfo>();

	private ConfigDataCharacterPerformanceInfo m_characterPerformanceSp;

	private int m_iVoiceIdx = -1;

	private float m_fVoiceCDTime = -1f;

	private float m_fVoiceAutoRefreshTime = -1f;

	public bool m_isUseBlackCatNpc;

	public bool m_bEnterVoicePlayed;

	private static int s_PerfOrderWithGood = 1;

	private static int s_PerfOrderWithStore = 200;

	private static int s_PerfOrder = 300;

	public CommonUIStateController m_uiStateDlg;

	public Text m_txtDlgContent;

	public void Create(Transform _1, StoreId _1 = StoreId.StoreId_None)
	{
		GameObject asset = AssetUtility.GetAsset<GameObject>(GetNpcSpinePath(_1));
		if (asset != null)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(asset);
			if (gameObject != null)
			{
				gameObject.SetParent(_1.gameObject);
				gameObject.transform.localPosition = Vector3.zero;
				gameObject.transform.localScale = Vector3.one;
			}
		}
	}

	public void Update()
	{
		if (Singleton<GuideManager>.Instance.isGuiding)
		{
			return;
		}
		if (m_fVoiceCDTime >= 0f)
		{
			m_fVoiceCDTime -= Time.deltaTime;
			if (m_fVoiceCDTime < 0f)
			{
				m_uiStateDlg.SetToUIStateExtra("Close");
				if (m_fVoiceAutoRefreshTime < 0f)
				{
					m_fVoiceAutoRefreshTime = Math.Max(1f, ConfigDataLoader.Instance.GetConfigDataStoreCatConsts(1).Value);
				}
			}
		}
		else if (m_fVoiceAutoRefreshTime >= 0f)
		{
			m_fVoiceAutoRefreshTime -= Time.deltaTime;
			if (m_fVoiceAutoRefreshTime < 0f)
			{
				PlayVoice(_1: true);
			}
		}
	}

	public void Reset()
	{
		m_fVoiceCDTime = -1f;
		m_fVoiceAutoRefreshTime = -1f;
		m_bEnterVoicePlayed = false;
	}

	public void UpdateNPCPerformatceInfo(IStore _1, bool _1 = true)
	{
		m_characterPerformanceInfoList.Clear();
		foreach (KeyValuePair<int, ConfigDataStoreCatDialogs> allConfigDataStoreCatDialog in ConfigDataLoader.Instance.GetAllConfigDataStoreCatDialogs())
		{
			if (allConfigDataStoreCatDialog.Value.Recm == 9 && ((m_isUseBlackCatNpc && _1.GetStoreID() == StoreId.StoreId_None) || (!m_isUseBlackCatNpc && _1.GetStoreID() == allConfigDataStoreCatDialog.Value.StoreID)))
			{
				m_characterPerformanceSp = ConfigDataLoader.Instance.GetConfigDataCharacterPerformanceInfo(allConfigDataStoreCatDialog.Value.PerformanceID);
			}
			else if (allConfigDataStoreCatDialog.Value.StoreID == _1.GetStoreID())
			{
				ConfigDataCharacterPerformanceInfo configDataCharacterPerformanceInfo = ConfigDataLoader.Instance.GetConfigDataCharacterPerformanceInfo(allConfigDataStoreCatDialog.Value.PerformanceID);
				if (configDataCharacterPerformanceInfo == null)
				{
					continue;
				}
				if (allConfigDataStoreCatDialog.Value.GoodsID.Count > 0)
				{
					string _2 = null;
					List<string> list = new List<string>();
					for (int i = 0; i < allConfigDataStoreCatDialog.Value.GoodsID.Count; i++)
					{
						if (_1.HasValidGoods(allConfigDataStoreCatDialog.Value.GoodsID.get_Item(i), ref _2))
						{
							list.Add(_2);
						}
					}
					if (list.Count > 0)
					{
						m_characterPerformanceInfoList.Add(new SortPerformanceInfo
						{
							Cfg = configDataCharacterPerformanceInfo,
							Order = s_PerfOrderWithGood + allConfigDataStoreCatDialog.Value.Recm,
							FmtParam = list
						});
					}
				}
				else
				{
					m_characterPerformanceInfoList.Add(new SortPerformanceInfo
					{
						Cfg = configDataCharacterPerformanceInfo,
						Order = s_PerfOrderWithStore + allConfigDataStoreCatDialog.Value.Recm,
						FmtParam = null
					});
				}
			}
			else if (m_isUseBlackCatNpc && allConfigDataStoreCatDialog.Value.StoreID == StoreId.StoreId_None)
			{
				ConfigDataCharacterPerformanceInfo configDataCharacterPerformanceInfo2 = ConfigDataLoader.Instance.GetConfigDataCharacterPerformanceInfo(allConfigDataStoreCatDialog.Value.PerformanceID);
				if (configDataCharacterPerformanceInfo2 != null)
				{
					m_characterPerformanceInfoList.Add(new SortPerformanceInfo
					{
						Cfg = configDataCharacterPerformanceInfo2,
						Order = s_PerfOrder + allConfigDataStoreCatDialog.Value.Recm
					});
				}
			}
		}
		m_characterPerformanceInfoList.Sort((SortPerformanceInfo sortPerformanceInfo, SortPerformanceInfo sortPerformanceInfo2) => sortPerformanceInfo.Order - sortPerformanceInfo2.Order);
		m_fVoiceAutoRefreshTime = 1.5f;
		m_iVoiceIdx = 0;
		if (!m_bEnterVoicePlayed)
		{
			if (_1)
			{
				PlayFirstEnterVoice(_1);
			}
			m_bEnterVoicePlayed = true;
		}
	}

	public void NPCClick()
	{
		if (!(m_fVoiceCDTime >= 0f))
		{
			PlayVoice(_1: false);
		}
	}

	public void PlayFirstEnterVoice(IStore _1)
	{
		if (Singleton<GuideManager>.Instance.isGuiding)
		{
			return;
		}
		ConfigDataStoreCatDialogs firstDialogsConfig = GetFirstDialogsConfig(_1.GetStoreID());
		if (firstDialogsConfig == null)
		{
			return;
		}
		ConfigDataCharacterPerformanceInfo configDataCharacterPerformanceInfo = ConfigDataLoader.Instance.GetConfigDataCharacterPerformanceInfo(firstDialogsConfig.PerformanceID);
		if (configDataCharacterPerformanceInfo == null)
		{
			return;
		}
		m_fVoiceCDTime = 3f;
		AudioPlayUtility.StopAudio(BlackJack.BJFramework.Runtime.AudioType.NpcSpeech);
		if (!string.IsNullOrEmpty(configDataCharacterPerformanceInfo.Voice))
		{
			m_fVoiceCDTime = 20f;
			AudioPlayUtility.PlaySpeechSound(configDataCharacterPerformanceInfo.Voice, () =>
			{
				m_fVoiceCDTime = 1f;
			});
		}
		m_uiStateDlg.SetToUIStateExtra("Show");
		m_txtDlgContent.text = ConfigDataUtils._0024kGb(configDataCharacterPerformanceInfo.WordStrKey);
	}

	public void PlaySpVoice()
	{
		if (m_fVoiceCDTime >= 0f || m_characterPerformanceSp == null || Singleton<GuideManager>.Instance.isGuiding)
		{
			return;
		}
		m_fVoiceCDTime = 2f;
		AudioPlayUtility.StopAudio(BlackJack.BJFramework.Runtime.AudioType.NpcSpeech);
		string voice = m_characterPerformanceSp.Voice;
		if (!string.IsNullOrEmpty(voice))
		{
			m_fVoiceCDTime = 20f;
			AudioPlayUtility.PlaySpeechSound(voice, () =>
			{
				m_fVoiceCDTime = 1f;
			});
		}
		m_uiStateDlg.SetToUIStateExtra("Show");
		m_txtDlgContent.text = ConfigDataUtils._0024kGb(m_characterPerformanceSp.WordStrKey);
	}

	public void PlayVoice(bool _1)
	{
		if (m_characterPerformanceInfoList.Count == 0 || Singleton<GuideManager>.Instance.isGuiding)
		{
			return;
		}
		int num = m_iVoiceIdx % m_characterPerformanceInfoList.Count;
		m_fVoiceCDTime = 3f;
		AudioPlayUtility.StopAudio(BlackJack.BJFramework.Runtime.AudioType.NpcSpeech);
		if (!_1)
		{
			string voice = m_characterPerformanceInfoList.get_Item(num).Cfg.Voice;
			if (!string.IsNullOrEmpty(voice))
			{
				m_fVoiceCDTime = 20f;
				AudioPlayUtility.PlaySpeechSound(voice, () =>
				{
					m_fVoiceCDTime = 1f;
				});
			}
		}
		m_uiStateDlg.SetToUIStateExtra("Show");
		if (m_characterPerformanceInfoList.get_Item(num).FmtParam != null && m_characterPerformanceInfoList.get_Item(num).FmtParam.Count > 0)
		{
			m_txtDlgContent.text = string.Format(ConfigDataUtils._0024kGb(m_characterPerformanceInfoList.get_Item(num).Cfg.WordStrKey), m_characterPerformanceInfoList.get_Item(num).FmtParam.get_Item(Time.frameCount % m_characterPerformanceInfoList.get_Item(num).FmtParam.Count));
		}
		else
		{
			m_txtDlgContent.text = ConfigDataUtils._0024kGb(m_characterPerformanceInfoList.get_Item(num).Cfg.WordStrKey);
		}
		m_iVoiceIdx = num + 1;
	}

	private ConfigDataStoreCatDialogs GetFirstDialogsConfig(StoreId _1)
	{
		int num = ConfigDataLoader.Instance.GetConfigDataStoreInfo((int)_1)?.EnterDialogId ?? 0;
		if (num <= 0)
		{
			num = ConfigDataLoader.Instance.GetConfigDataStoreCatConsts(3).Value;
		}
		return ConfigDataLoader.Instance.GetConfigDataStoreCatDialogs(num);
	}

	private string GetNpcSpinePath(StoreId _1)
	{
		ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo((int)_1);
		string text = ((configDataStoreInfo == null) ? string.Empty : configDataStoreInfo.NpcPath);
		if (string.IsNullOrEmpty(text))
		{
			text = ConfigDataLoader.Instance.GetConfigDataConfigableConst(259).StringValue;
			m_isUseBlackCatNpc = true;
		}
		return text;
	}
}
