using System;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.Helper;
using UnityEngine;

public class UINode_CircuitCell : MonoBehaviour
{
	private static int LENGTH = 50;

	public UI2DSprite sprite_bg;

	public UI2DSprite sprite_icon;

	public UI2DSprite sprite_kuang;

	public GameObject uiObj_line;

	public UI2DSprite sprite_point;

	public UI2DSprite sprite_lineLeft;

	public UI2DSprite sprite_lineRight;

	public UI2DSprite sprite_lineUp;

	public UI2DSprite sprite_lineDown;

	private VecInt2 _pos;

	private Vector3 _creenPosition;

	private UINode_CircuitCell _linkCell;

	public GameData_CircuitItem CircuitItemData;

	private Color _color = CommonColor.C_FFFFFF;

	[SerializeField]
	public VecInt2 Pos => _pos;

	[SerializeField]
	public Vector3 ScreenPosition => _creenPosition;

	public UINode_CircuitCell LinkCell => _linkCell;

	public Color Color => _color;

	public void InitCell(VecInt2 pos, int dataIndex)
	{
		_pos = pos;
		_linkCell = null;
		RefreshLinkLine();
		CircuitItemData = Singleton<DataHub>.Get().GetData<GameData_CircuitItem>(dataIndex);
		RefreshData();
	}

	public void UpdateScreenPosition()
	{
		Camera uICamera = MonoSingleton<GUIRoot>.Get().UICamera;
		if (uICamera != null)
		{
			_creenPosition = GLMisc.GetScreenPositionFromWorldPosition(uICamera, transform.position);
		}
	}

	public void RefreshSelect()
	{
		GLMisc.SetUI2DSprite_Circuit(sprite_kuang, "pic_圆黑选择");
	}

	public void ResetCell()
	{
		ClearLink();
		RefreshData();
	}

	public void ClearLink()
	{
		_linkCell = null;
		RefreshLinkLine();
	}

	public void RefreshEmpty()
	{
		GLMisc.SetActive(sprite_icon, in_enable: false);
		GLMisc.SetUI2DSprite_Circuit(sprite_kuang, "pic_圆黑普通");
		GLMisc.SetColor(sprite_bg, CommonColor.C_FFFFFF, 127);
	}

	public void RefreshLinkSuccess(Color target, bool isEnd)
	{
		GLMisc.SetColor(sprite_bg, target);
		if (isEnd)
		{
			GLMisc.SetUI2DSprite_Circuit(sprite_kuang, "pic_圆橘连通");
		}
	}

	public void RefreshLinked(UINode_CircuitCell target)
	{
		RefreshColor(target);
		GLMisc.SetActive(uiObj_line, in_enable: true);
		HideLinkLine();
		GLMisc.SetActive(sprite_point, in_enable: true);
	}

	public void RefreshColor(UINode_CircuitCell target)
	{
		GLMisc.SetColor(sprite_lineDown, target.Color);
		GLMisc.SetColor(sprite_lineUp, target.Color);
		GLMisc.SetColor(sprite_lineRight, target.Color);
		GLMisc.SetColor(sprite_lineLeft, target.Color);
		GLMisc.SetColor(sprite_point, target.Color);
	}

	public void LinkTargetCell(UINode_CircuitCell target)
	{
		_linkCell = target;
		RefreshLinkLine();
	}

	private void RefreshLinkLine()
	{
		if (_linkCell == null)
		{
			GLMisc.SetActive(uiObj_line, in_enable: false);
			return;
		}
		HideLinkLine();
		VecInt2 pos = _linkCell.Pos;
		if (pos.x == _pos.x && Math.Abs(pos.y - _pos.y) == 1)
		{
			GLMisc.SetActive(uiObj_line, in_enable: true);
			if (pos.y > _pos.y)
			{
				GLMisc.SetActive(sprite_lineUp, in_enable: true);
			}
			else
			{
				GLMisc.SetActive(sprite_lineDown, in_enable: true);
			}
		}
		else if (pos.y == _pos.y && Math.Abs(pos.x - _pos.x) == 1)
		{
			GLMisc.SetActive(uiObj_line, in_enable: true);
			if (pos.x > _pos.x)
			{
				GLMisc.SetActive(sprite_lineRight, in_enable: true);
			}
			else
			{
				GLMisc.SetActive(sprite_lineLeft, in_enable: true);
			}
		}
		else
		{
			GLMisc.SetActive(uiObj_line, in_enable: false);
		}
	}

	private void HideLinkLine()
	{
		GLMisc.SetActive(sprite_lineDown, in_enable: false);
		GLMisc.SetActive(sprite_lineUp, in_enable: false);
		GLMisc.SetActive(sprite_lineRight, in_enable: false);
		GLMisc.SetActive(sprite_lineLeft, in_enable: false);
	}

	private void RefreshData()
	{
		if (CircuitItemData != null)
		{
			GLMisc.SetActive(sprite_icon, in_enable: true);
			GLMisc.SetUI2DSprite_Circuit(sprite_icon, CircuitItemData.Icon);
			GLMisc.SetUI2DSprite_Circuit(sprite_kuang, "pic_圆黑普通");
			_color = GLMisc.Color(CircuitItemData.Color);
			GLMisc.SetColor(sprite_bg, _color);
		}
		else
		{
			RefreshEmpty();
		}
	}

	public bool CheckIsTouch(Vector3 vector3)
	{
		_ = _creenPosition;
		float x = _creenPosition.x;
		float y = _creenPosition.y;
		if (vector3.x >= x - (float)LENGTH && vector3.x <= x + (float)LENGTH && vector3.y >= y - (float)LENGTH)
		{
			return vector3.y <= y + (float)LENGTH;
		}
		return false;
	}

	public bool IsWall()
	{
		if (CircuitItemData != null)
		{
			return CircuitItemData.Type == 2;
		}
		return false;
	}

	public int GetLinkId()
	{
		if (CircuitItemData != null)
		{
			return CircuitItemData.ID;
		}
		return 0;
	}

	public bool IsLinkedOtherCell()
	{
		return _linkCell != null;
	}

	public bool CheckCanLinkLastCell(VecInt2 vec)
	{
		if (vec.x == _pos.x && Math.Abs(vec.y - _pos.y) == 1)
		{
			return true;
		}
		if (vec.y == _pos.y && Math.Abs(vec.x - _pos.x) == 1)
		{
			return true;
		}
		return false;
	}
}
