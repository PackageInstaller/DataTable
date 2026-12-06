using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonEventTriggerListener : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerUpHandler, IPointerDownHandler
{
	public delegate void KLCLKGNOJHB(GameObject PJIBLJBPEAO);

	public KLCLKGNOJHB onClick;

	public KLCLKGNOJHB onDown;

	public KLCLKGNOJHB onEnter;

	public KLCLKGNOJHB onExit;

	public KLCLKGNOJHB onUp;

	public KLCLKGNOJHB onSelect;

	public KLCLKGNOJHB onUpdateSelect;

	public KLCLKGNOJHB onPress;

	public float dragTime = 0.2f;

	private float HELCDADGFIP;

	private bool GECDLADIBND;

	public int paramIndex;

	public object param;

	public object paramData;

	[CompilerGenerated]
	private bool OOAHHGEHIDK__BackingField;

	private uint FIKGBNBAOAI;

	private uint JGPMGLAOMII;

	private Button CAAHHOLMCNP;

	public bool CAFLFBKFPLM => GECDLADIBND;

	public bool FMOEFMFJOOK
	{
		[CompilerGenerated]
		get
		{
			return OOAHHGEHIDK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OOAHHGEHIDK__BackingField = value;
		}
	}

	public uint BBEMADFJCNO
	{
		get
		{
			return FIKGBNBAOAI;
		}
		set
		{
			FIKGBNBAOAI = value;
		}
	}

	private void Update()
	{
		if (GECDLADIBND && onPress != null)
		{
			onPress(gameObject);
		}
		if (GECDLADIBND)
		{
			HELCDADGFIP += Time.deltaTime;
		}
	}

	public void OnPointerEnter(PointerEventData IKDKPBFGCLO)
	{
		if (onEnter != null)
		{
			onEnter(gameObject);
		}
	}

	public void BKLNOBHICGJ()
	{
		if (!FMOEFMFJOOK)
		{
			CAAHHOLMCNP = gameObject.GetComponent<Button>();
			if (CAAHHOLMCNP != null)
			{
				CAAHHOLMCNP.onClick.AddListener(NOMLDKEONGE);
			}
			else
			{
				LoggerHelper.Error("找不到Button组件 " + gameObject.name);
			}
			FMOEFMFJOOK = true;
		}
	}

	public void OnPointerExit(PointerEventData IKDKPBFGCLO)
	{
		if (onExit != null)
		{
			onExit(gameObject);
		}
	}

	public void MODICEEOPPK()
	{
		if (FMOEFMFJOOK)
		{
			CAAHHOLMCNP = gameObject.GetComponent<Button>();
			if (CAAHHOLMCNP != null)
			{
				CAAHHOLMCNP.onClick.RemoveListener(NOMLDKEONGE);
			}
			else
			{
				LoggerHelper.Error("找不到Button组件 " + gameObject.name);
			}
			FMOEFMFJOOK = false;
		}
	}

	public void OnPointerUp(PointerEventData IKDKPBFGCLO)
	{
		if (onUp != null)
		{
			onUp(gameObject);
		}
		GECDLADIBND = false;
	}

	public static ButtonEventTriggerListener GMBACJEEACH(Component AAKDAINNPBB, uint FIKGBNBAOAI = 0u)
	{
		if (AAKDAINNPBB == null || AAKDAINNPBB.gameObject == null)
		{
			LoggerHelper.Error("ButtonEventTriggerListener Error Component is Null");
			return null;
		}
		return GMBACJEEACH(AAKDAINNPBB.gameObject, FIKGBNBAOAI);
	}

	public void NOMLDKEONGE()
	{
		if (onClick != null)
		{
			uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			if (num - JGPMGLAOMII >= FIKGBNBAOAI)
			{
				JGPMGLAOMII = num;
				onClick(gameObject);
				Singleton<MessageSystemEx>.Instance.SendMessage(301025u, null, gameObject);
			}
		}
	}

	public void OnPointerDown(PointerEventData IKDKPBFGCLO)
	{
		if (onDown != null)
		{
			onDown(gameObject);
		}
		GECDLADIBND = true;
	}

	private void OnDestroy()
	{
		if (CAAHHOLMCNP != null)
		{
			CAAHHOLMCNP.onClick.RemoveAllListeners();
		}
		onClick = null;
		CAAHHOLMCNP = null;
	}

	public static ButtonEventTriggerListener GMBACJEEACH(GameObject PJIBLJBPEAO, uint FIKGBNBAOAI = 0u)
	{
		ButtonEventTriggerListener buttonEventTriggerListener = PJIBLJBPEAO.GetComponent<ButtonEventTriggerListener>();
		if (buttonEventTriggerListener == null)
		{
			buttonEventTriggerListener = PJIBLJBPEAO.AddComponent<ButtonEventTriggerListener>();
		}
		if (!buttonEventTriggerListener.FMOEFMFJOOK)
		{
			buttonEventTriggerListener.BKLNOBHICGJ();
		}
		buttonEventTriggerListener.FIKGBNBAOAI = FIKGBNBAOAI;
		return buttonEventTriggerListener;
	}
}
