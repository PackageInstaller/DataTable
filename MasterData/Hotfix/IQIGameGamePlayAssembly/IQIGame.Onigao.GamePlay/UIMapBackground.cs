using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIMapBackground : MonoBehaviour
{
	public ExRawImage[] rooms;

	public Vector2 wh { get; private set; }

	public Vector2 centerOffset { get; private set; }

	private void Awake()
	{
		Rect rect = (transform as RectTransform).rect;
		wh = new Vector2(rect.width, rect.height);
	}

	public void InitView(Vector2 offset, Quaternion rotation)
	{
		(transform as RectTransform).anchoredPosition = offset;
		transform.localRotation = rotation;
		centerOffset = (Vector2)(rotation * (wh * 0.5f)) + offset;
		gameObject.SetActive(value: true);
	}

	public void ResetView()
	{
		try
		{
			transform.SetParent(ManagerCenter.UI.commonPoolRoot, worldPositionStays: false);
			transform.localScale = Vector3.one;
			transform.localRotation = Quaternion.identity;
			transform.localPosition = Vector3.zero;
			centerOffset = Vector2.zero;
			if (rooms != null)
			{
				for (int i = 0; i < rooms.Length; i++)
				{
					ExRawImage exRawImage = rooms[i];
					if (exRawImage != null)
					{
						exRawImage.color = Color.white;
					}
				}
			}
			gameObject.SetActive(value: false);
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
	}

	public void HilightRoom(int roomId)
	{
		if (rooms == null || rooms.Length == 0)
		{
			return;
		}
		for (int i = 0; i < rooms.Length; i++)
		{
			ExRawImage exRawImage = rooms[i];
			if (exRawImage != null)
			{
				exRawImage.color = ((i == roomId) ? Color.white : GetColorOfRoomOnPlayerNotIn(i));
			}
		}
	}

	private Color GetColorOfRoomOnPlayerNotIn(int index)
	{
		if (index == 0)
		{
			return APICommon.ConvertHexRGB2Color(8355711);
		}
		return new Color(1f, 1f, 1f, 0f);
	}
}
