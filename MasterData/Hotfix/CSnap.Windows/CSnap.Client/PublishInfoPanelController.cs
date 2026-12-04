#define LOG_WARNING
#define LOG_PUBLISH
using System.Text;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Performance;
using Model;
using UnityEngine;

namespace CSnap.Client;

public class PublishInfoPanelController : MonoBehaviour
{
	private static PublishInfoPanelController _instance;

	private RectTransform _txtLbRectTransform;

	private MonoPublishInfoPanelController _monoData;

	private string _dsVersion;

	private string _resVersion;

	private readonly StringBuilder _debugInfoBuilder = new StringBuilder(128);

	private static StringBuilder _DecodebuilderStr;

	private static StringBuilder _EncodebuilderStr;

	private const float InBattlePosX = 135f;

	private const float OutOfBattlePosX = 35f;

	private int frameCount;

	private ModelPlayer _modelPlayer;

	private bool _isInBattle;

	private int _frameCount;

	private bool isOutOfMaxPing;

	private static readonly Color32 TextFillColor = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, 230);

	private Color _strokeGreen;

	private Color _strokeYellow;

	private Color _strokeRed;

	private const int MaxPing = 500;

	private const string outOfPing = "999ms";

	public static PublishInfoPanelController Instance
	{
		get
		{
			if (_instance == null)
			{
				GameObject gameObject = AssetFacade4Battle.InstantiateGameObject("PublishInfoPanelController");
				Object.DontDestroyOnLoad(gameObject);
				_instance = gameObject.GetComponent<PublishInfoPanelController>();
			}
			return _instance;
		}
	}

	public bool IsEncodeVersion => true;

	public static string GetDecodeBuilder()
	{
		return _DecodebuilderStr.ToString();
	}

	public static void StartUp()
	{
		if (_instance == null)
		{
			GameObject gameObject = AssetFacade4Battle.InstantiateGameObject("PublishInfoPanelController");
			Object.DontDestroyOnLoad(gameObject);
			_instance = gameObject.GetComponent<PublishInfoPanelController>();
		}
		_instance.gameObject.SetActive(value: true);
		_instance.ExitBattle();
	}

	public static void ShutDown()
	{
		if (_instance != null)
		{
			_instance.gameObject.SetActive(value: false);
		}
	}

	private void Awake()
	{
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoPublishInfoPanelController>();
		}
		if (_monoData != null && _monoData.txtLb != null)
		{
			_txtLbRectTransform = _monoData.txtLb.GetComponent<RectTransform>();
		}
		else
		{
			CSnapLogInstance.Warning("[PublishInfoPanelController] txtLb component is not assigned in MonoPublishInfoPanelController!");
		}
		TextAsset textAsset = AssetFacade4Battle.LoadAsset<TextAsset>("Assets/GameRes/Configs/Server/DsVersion.txt");
		_dsVersion = (textAsset ? textAsset.text.Trim() : "0");
		_resVersion = HotfixStart.GetResVersion();
		ColorUtility.TryParseHtmlString("#39ff7a", out _strokeGreen);
		ColorUtility.TryParseHtmlString("#fffc1e", out _strokeYellow);
		ColorUtility.TryParseHtmlString("#ff301a", out _strokeRed);
		ExitBattle();
	}

	private (long userId, long battleId) GetBattlePrerequisites()
	{
		if (_modelPlayer == null)
		{
			_modelPlayer = ModelFacade4All.GetModel<ModelPlayer>();
		}
		uint num = _modelPlayer?.RoleId ?? 0;
		uint battleId = DSConnectionBlackBoard.BattleId;
		return (userId: num, battleId: battleId);
	}

	public void InBattle()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world == null || !world.IsStandalone)
		{
			_isInBattle = true;
			var (num, num2) = GetBattlePrerequisites();
			string text;
			if (IsEncodeVersion)
			{
				text = GameIdGenerator.GenerateBattleId(num, num2, _dsVersion, _resVersion);
			}
			else
			{
				DeviceLevel curDeviceLevel = MonoSingleton<QualityManager>.Instance.CurDeviceLevel;
				_ = MonoSingleton<QualityManager>.Instance.SOCInfo;
				_ = MonoSingleton<QualityManager>.Instance.SocScore;
				_debugInfoBuilder.Clear();
				_debugInfoBuilder.Append(num).Append("_");
				_debugInfoBuilder.Append(num2).Append("_");
				_debugInfoBuilder.Append(_dsVersion).Append("_");
				_debugInfoBuilder.Append(_resVersion).Append("_");
				_debugInfoBuilder.Append((int)curDeviceLevel);
				text = _debugInfoBuilder.ToString();
			}
			_monoData.txtPing.enabled = true;
			_monoData.txtLb.text = text;
			if (world != null && !world.IsStandalone && _txtLbRectTransform != null)
			{
				Vector2 anchoredPosition = _txtLbRectTransform.anchoredPosition;
				_txtLbRectTransform.anchoredPosition = new Vector2(135f, anchoredPosition.y);
			}
			Log.Publish($"[EncodeBattle]:InBattle->IsEncode = {IsEncodeVersion},display:{text}");
		}
	}

	public void Clear()
	{
		_monoData.txtLb.text = string.Empty;
		_monoData.txtPing.text = string.Empty;
	}

	public void ExitBattle()
	{
		_isInBattle = false;
		if (_modelPlayer == null)
		{
			_modelPlayer = ModelFacade4All.GetModel<ModelPlayer>();
		}
		uint num = _modelPlayer?.RoleId ?? 0;
		string text;
		if (IsEncodeVersion)
		{
			text = GameIdGenerator.GenerateFeedbackId(num, _dsVersion, _resVersion);
		}
		else
		{
			_debugInfoBuilder.Clear();
			_debugInfoBuilder.Append($"UID:{num} | DS:{_dsVersion} | Res:{_resVersion}");
			text = _debugInfoBuilder.ToString();
		}
		_monoData.txtLb.text = text;
		_monoData.txtPing.enabled = false;
		if (_txtLbRectTransform != null)
		{
			Vector2 anchoredPosition = _txtLbRectTransform.anchoredPosition;
			_txtLbRectTransform.anchoredPosition = new Vector2(35f, anchoredPosition.y);
		}
		CSnapLogInstance.Publish($"[EncodeBattle]:ExitBattle->IsEncode = {IsEncodeVersion},display:{text}");
	}

	private void Update()
	{
		if (_isInBattle && _frameCount++ >= 5)
		{
			_frameCount = 0;
			UpdatePing();
		}
	}

	private void UpdatePing()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world == null || world.IsStandalone || !world.GetSingletonComponent<ReplicatedSessionComponent>().IsLoadOver)
		{
			return;
		}
		ReplicatedSessionComponent singletonComponent = world.GetSingletonComponent<ReplicatedSessionComponent>();
		if (singletonComponent.ConnectionState == EConnectionState.Connected)
		{
			uint ping = singletonComponent.Ping;
			isOutOfMaxPing = ping > 500;
			if (isOutOfMaxPing)
			{
				_monoData.txtPing.color = _strokeRed;
				_monoData.txtPing.SetText("999ms");
				return;
			}
			Color color;
			if (ping <= 50)
			{
				color = _strokeGreen;
			}
			else
			{
				color = ((ping <= 50 || ping > 120) ? _strokeRed : _strokeYellow);
			}
			_monoData.txtPing.color = color;
			string text = IntToStringCache.ToStringCachedMS((int)ping);
			_monoData.txtPing.SetText(text);
		}
		else
		{
			_monoData.txtPing.color = _strokeRed;
			_monoData.txtPing.SetText("999ms");
		}
	}

	private void OnDestroy()
	{
		_instance = null;
	}

	public void InBattleLoading()
	{
	}
}
