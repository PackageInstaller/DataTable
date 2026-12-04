using System;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using UnityEngine;
using UnityEngine.EventSystems;

public class ShortClickOnly : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerExitHandler
{
	[Header("长按判定时间（秒）")]
	[SerializeField]
	private float longPressTime = 0.2f;

	[Header("音效Id")]
	[SerializeField]
	private ButtonAudioType audioType = ButtonAudioType.Common;

	private bool _isPointerDown;

	private float _downTime;

	public event Action onShortClick;

	private void OnDestroy()
	{
		onShortClick = null;
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		_isPointerDown = true;
		_downTime = Time.realtimeSinceStartup;
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		if (_isPointerDown && Time.realtimeSinceStartup - _downTime < longPressTime)
		{
			ShortClickResponse();
		}
		_isPointerDown = false;
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		_isPointerDown = false;
	}

	private void ShortClickResponse()
	{
		onShortClick?.Invoke();
		ManagerCenter.Audio.PlayAudioById(APICommon.GetButtonAudioId(audioType));
	}
}
