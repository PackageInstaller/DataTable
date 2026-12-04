using System;
using CSnap.Core;
using CSnap.Performance;
using UnityEngine;
using UnityEngine.EventSystems;

namespace CSnap.Client;

public class WaterMarkTextPanelController : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler, IPointerDownHandler, IPointerUpHandler
{
	private MonoWaterMarkTextPanel monoData;

	[Header("描边颜色数据")]
	public Color32 outlineColor = new Color32(byte.MaxValue, 0, 0, byte.MaxValue);

	[Header("描边颜色强度")]
	public float outlineWidth = 0.3f;

	[Header("设备名称")]
	private string _deviceName = string.Empty;

	private string _uid = string.Empty;

	private bool bCanTick;

	private string _fps;

	private string _device;

	private string _graphicQuality;

	private string UID;

	private float thisUpdateInterval = 1f;

	private float accum;

	private int frames;

	private float timeLeft;

	private string pointerEnter = string.Empty;

	private void Awake()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoWaterMarkTextPanel>();
		}
	}

	protected void Start()
	{
		_deviceName = SystemInfo.deviceName;
		timeLeft = thisUpdateInterval;
		_fps = monoData.txtFPS.text;
		_device = monoData.txtDevice.text;
		_graphicQuality = monoData.txtGraphicQuality.text;
		UID = monoData.txtUID.text;
		SetDebugInfoOpen(isOpen: false);
		UnityEngine.Object.DontDestroyOnLoad(transform.parent);
		int num = PlayerPrefs.GetInt("[SRDebug]DebugInfo", 4);
		gameObject.SetActive((num & 4) != 0);
	}

	protected void OnEnable()
	{
		monoData.btnDebug.onClick.AddListener(OnClickBtnDebug);
	}

	protected void OnDisable()
	{
		monoData.btnDebug.onClick.RemoveListener(OnClickBtnDebug);
	}

	protected void Update()
	{
		if (bCanTick)
		{
			timeLeft -= Time.unscaledDeltaTime;
			accum += Time.unscaledDeltaTime;
			frames++;
			if (timeLeft <= 0f)
			{
				int num = ((accum > 0f) ? ((int)((float)frames / accum)) : 0);
				monoData.txtFPS.text = string.Format(_fps, num);
				timeLeft += thisUpdateInterval;
				accum = 0f;
				frames = 0;
			}
			monoData.txtGraphicQuality.text = string.Format(_graphicQuality, MonoSingleton<QualityManager>.Instance?.CurQualityLevel);
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		UpdatePointerOverTxt();
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		UpdatePointerOverTxt();
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		UpdatePointerOverTxt();
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		throw new NotImplementedException();
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		throw new NotImplementedException();
	}

	private void UpdatePointerOverTxt()
	{
		if (!bCanTick)
		{
			monoData.txtPointerOver.text = string.Empty;
			return;
		}
		string text = "<<PointerEnter:\nPointerPress:\nLastPointerClick:>>";
		monoData.txtPointerOver.text = text;
	}

	protected void SetTextOutline(UITextMeshPro textMeshPro)
	{
		textMeshPro.outlineColor = outlineColor;
		textMeshPro.outlineWidth = outlineWidth;
	}

	protected void OnDestroy()
	{
		_fps = (_device = (_graphicQuality = (UID = string.Empty)));
		_deviceName = string.Empty;
		accum = (timeLeft = 0f);
		frames = 0;
	}

	public void SetModelPlayer(ulong uid)
	{
		_uid = uid.ToString();
		if (bCanTick)
		{
			monoData.txtUID.text = string.Format(UID, uid);
		}
	}

	public void SetDebugInfoOpen(bool isOpen)
	{
		if (!isOpen)
		{
			monoData.txtFPS.text = string.Empty;
			monoData.txtDevice.text = string.Empty;
			monoData.txtGraphicQuality.text = string.Empty;
			monoData.txtUID.text = string.Empty;
			monoData.txtPointerOver.text = string.Empty;
			bCanTick = false;
		}
		else
		{
			bCanTick = true;
			monoData.txtDevice.text = string.Format(_device, _deviceName);
			monoData.txtUID.text = string.Format(UID, _uid);
		}
	}

	private void OnClickBtnDebug()
	{
		SetDebugInfoOpen(!bCanTick);
	}
}
