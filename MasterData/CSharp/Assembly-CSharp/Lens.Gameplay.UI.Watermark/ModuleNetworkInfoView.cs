using Azur.Gameplay.Core.Net;
using Azur.Gameplay.PlayerModule;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.UI.Watermark;

public class ModuleNetworkInfoView : MonoBehaviour
{
	private const float RefreshInterval = 2f;

	private const int MaxPingDisplay = 999;

	private static readonly Color32 ColorGood = new Color32(29, 231, 105, byte.MaxValue);

	private static readonly Color32 ColorMid = new Color32(byte.MaxValue, 181, 23, byte.MaxValue);

	private static readonly Color32 ColorBad = new Color32(byte.MaxValue, 42, 42, byte.MaxValue);

	private static readonly Color32 ColorUnknown = new Color32(160, 160, 160, byte.MaxValue);

	[SerializeField]
	private Transform m_root;

	[SerializeField]
	private Transform m_imgNetRoot;

	[SerializeField]
	private Graphic[] m_signBars = new Graphic[3];

	[SerializeField]
	private TMP_Text m_txtNet;

	[SerializeField]
	private TMP_Text m_txtUid;

	private float m_nextRefreshTime;

	private bool m_rootVisible;

	private bool m_rootVisibleInitialized;

	private static bool s_inGameLogInitialized;

	private static bool s_lastWorldCreated;

	private static bool s_lastInGame;

	private void Awake()
	{
		if (m_imgNetRoot == null)
		{
			m_imgNetRoot = base.transform.Find("imgNet");
		}
		if ((m_signBars == null || m_signBars.Length < 3 || m_signBars[0] == null) && m_imgNetRoot != null)
		{
			m_signBars = new Graphic[3];
			for (int i = 0; i < 3; i++)
			{
				Transform transform = m_imgNetRoot.Find("imgSign" + (i + 1));
				if (transform != null)
				{
					m_signBars[i] = transform.GetComponent<Graphic>();
				}
			}
		}
		if (m_txtNet == null)
		{
			Transform transform2 = base.transform.Find("txt_net");
			if (transform2 != null)
			{
				m_txtNet = transform2.GetComponent<TMP_Text>() ?? transform2.GetComponent<LTextMeshProUGUI>();
			}
		}
		if (m_txtUid == null)
		{
			Transform transform3 = base.transform.Find("txt_uid");
			if (transform3 != null)
			{
				m_txtUid = transform3.GetComponent<TMP_Text>() ?? transform3.GetComponent<LTextMeshProUGUI>();
			}
		}
	}

	private void OnEnable()
	{
		m_nextRefreshTime = 0f;
		RefreshRootVisible();
	}

	private void Update()
	{
		if (!RefreshRootVisible())
		{
			m_nextRefreshTime = 0f;
		}
		else if (!(Time.unscaledTime < m_nextRefreshTime))
		{
			m_nextRefreshTime = Time.unscaledTime + 2f;
			RefreshView();
		}
	}

	private bool RefreshRootVisible()
	{
		bool flag = IsAzurWorldInGame();
		if (m_rootVisibleInitialized && m_rootVisible == flag)
		{
			return flag;
		}
		m_rootVisibleInitialized = true;
		m_rootVisible = flag;
		if (m_root != null)
		{
			m_root.gameObject.SetActive(flag);
		}
		return flag;
	}

	private static bool IsAzurWorldInGame()
	{
		bool worldCreated = AzurWorld.WorldCreated;
		bool flag = false;
		if (worldCreated)
		{
			flag = AzurWorld.Instance?.inGame ?? false;
		}
		if (!s_inGameLogInitialized || s_lastWorldCreated != worldCreated || s_lastInGame != flag)
		{
			s_inGameLogInitialized = true;
			s_lastWorldCreated = worldCreated;
			s_lastInGame = flag;
		}
		return worldCreated & flag;
	}

	private void RefreshView()
	{
		MainHeartPingCache instance = MainHeartPingCache.GetInstance();
		bool flag = ComputeHasMeaningfulLatency(instance);
		int latencyMs = (flag ? Mathf.Clamp(Mathf.RoundToInt(instance.GetAverageOfLast(3)), 0, 999) : 0);
		int tier = ResolveTier(latencyMs, flag);
		ApplyTierVisual(tier, latencyMs, flag);
		RefreshUidText();
	}

	private static bool ComputeHasMeaningfulLatency(MainHeartPingCache cache)
	{
		if (cache == null || cache.Count <= 0)
		{
			return false;
		}
		if (Application.internetReachability == NetworkReachability.NotReachable)
		{
			return false;
		}
		return NetManager.GameConnectStatus == EGameConnectStatus.InGame;
	}

	private static int ResolveTier(int latencyMs, bool hasSample)
	{
		if (!hasSample)
		{
			return -1;
		}
		if (latencyMs <= 100)
		{
			return 0;
		}
		if (latencyMs <= 200)
		{
			return 1;
		}
		return 2;
	}

	private void ApplyTierVisual(int tier, int latencyMs, bool hasSample)
	{
		Color32 color;
		int num;
		switch (tier)
		{
		case 0:
			color = ColorGood;
			num = 3;
			break;
		case 1:
			color = ColorMid;
			num = 2;
			break;
		case 2:
			color = ColorBad;
			num = 1;
			break;
		default:
			color = ColorUnknown;
			num = 3;
			break;
		}
		if (m_txtNet != null)
		{
			m_txtNet.text = (hasSample ? $"{latencyMs}ms" : "--ms");
		}
		if (m_signBars == null)
		{
			return;
		}
		for (int i = 0; i < m_signBars.Length; i++)
		{
			Graphic graphic = m_signBars[i];
			if (!(graphic == null))
			{
				bool flag = i < num;
				graphic.gameObject.SetActive(flag);
				if (flag)
				{
					graphic.color = ((tier < 0) ? ColorUnknown : color);
				}
			}
		}
	}

	private void RefreshUidText()
	{
		if (m_txtUid == null)
		{
			return;
		}
		PlayerManager playerMgr = AzurWorld.playerMgr;
		if (playerMgr == null)
		{
			return;
		}
		ulong myDisplayPlayerId = playerMgr.myDisplayPlayerId;
		if (myDisplayPlayerId != 0)
		{
			string waterMaskTag = AppConfigManager.WaterMaskTag;
			string text = (string.IsNullOrWhiteSpace(waterMaskTag) ? ("UID:" + myDisplayPlayerId) : ("{" + waterMaskTag + "}" + myDisplayPlayerId));
			if (m_txtUid.text != text)
			{
				m_txtUid.text = text;
			}
		}
	}
}
