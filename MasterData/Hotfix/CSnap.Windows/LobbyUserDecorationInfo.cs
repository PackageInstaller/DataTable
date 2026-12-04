using CSnap.Client;
using UnityEngine;
using cfg.common;

public struct LobbyUserDecorationInfo
{
	public int id;

	public GameObject gObj;

	private Animation _anim;

	private string _animInKey;

	private Animation _animLoop;

	private string _animLoopKey;

	private ComUserTitleAssetsRefItemView _item;

	private RectTransform _rectTrans;

	public ComUserTitleAssetsRefItemView Item
	{
		get
		{
			if (_item == null && gObj != null)
			{
				_item = gObj.GetComponent<ComUserTitleAssetsRefItemView>();
			}
			return _item;
		}
	}

	public RectTransform RectTrans
	{
		get
		{
			if (_rectTrans == null && gObj != null)
			{
				_rectTrans = gObj.transform as RectTransform;
			}
			return _rectTrans;
		}
	}

	public void RefreshData()
	{
		if (!(gObj != null))
		{
			return;
		}
		DecorationConfig decorationConfig = PbConfigManager.GetTables().TbDecoration.Get(id);
		if (decorationConfig.Type == 7)
		{
			string text = decorationConfig.Prefab.Replace("_", "");
			_animInKey = "Ani_" + text + "_In";
			_animLoopKey = "Ani_" + text + "_Loop";
			Transform transform = gObj.transform.Find("Root");
			if (transform != null)
			{
				_anim = transform.GetComponent<Animation>();
				Transform transform2 = transform.transform.Find("img_Bg");
				if (transform2 != null)
				{
					_animLoop = transform2.GetComponent<Animation>();
				}
			}
		}
		else
		{
			_anim = gObj.GetComponent<Animation>();
		}
	}

	public void Play()
	{
		if (_anim != null)
		{
			if (string.IsNullOrEmpty(_animInKey))
			{
				_anim.Play();
			}
			else
			{
				_anim.Play(_animInKey);
			}
		}
		if (_animLoop != null)
		{
			if (string.IsNullOrEmpty(_animLoopKey))
			{
				_animLoop.Play();
			}
			else
			{
				_animLoop.Play(_animLoopKey);
			}
		}
	}
}
