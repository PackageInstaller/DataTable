using System;
using System.Collections.Generic;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

namespace App.GameLogic.UI.UI_DungeonEntrance;

public class UIComponent_Chessman : UIComponentBase
{
	private static readonly int _PER_LINE_POS = 247;

	private static readonly int _MAX_CHESSMAN = 4;

	[Header("四种类型棋子")]
	public GameObject[] arrObj_type = new GameObject[_MAX_CHESSMAN];

	public UI2DSprite[] arrSprite_icon = new UI2DSprite[_MAX_CHESSMAN];

	private Vector2 _startPos;

	private List<int> _posiInfo = new List<int>();

	private int _index;

	public List<int> PosiInfo => _posiInfo;

	public override void Reset()
	{
	}

	public void Init(List<int> posi, string icon, int index)
	{
		_posiInfo = posi;
		_index = index;
		GLMisc.SetActive(arrObj_type[posi.get_Item(2) - 1], in_enable: true);
		arrSprite_icon[posi.get_Item(2) - 1].sprite2D = MonoSingleton<UIAtlasMgr>.Get().Dungeon.GetSprite(icon);
		transform.localPosition = new Vector3(posi.get_Item(0) * _PER_LINE_POS, -posi.get_Item(1) * _PER_LINE_POS);
	}

	public void RefreshPosi(int xAdd, int yAdd)
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_LeisureGame_Klotski_MoveAdd>()?.Invoke();
		_posiInfo.get_Item(0) += xAdd;
		_posiInfo.get_Item(1) += yAdd;
		TweenerCore<Vector3, Vector3, VectorOptions> t = DOTween.To(() => transform.localPosition, (Vector3 a) =>
		{
			transform.localPosition = a;
		}, transform.localPosition + new Vector3(xAdd * _PER_LINE_POS, -yAdd * _PER_LINE_POS), 0.3f);
		t.SetEase(Ease.InOutExpo);
		if (_posiInfo.get_Item(0) == 1 && _posiInfo.get_Item(1) == 3 && _posiInfo.get_Item(2) == 1)
		{
			t.OnComplete(() =>
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_LeisureGame_Klotski_Win>()?.Invoke();
			});
		}
	}

	public void CB_DragStart()
	{
		StartRecord();
	}

	public void CB_DragEnd()
	{
		EndRecord();
	}

	private void StartRecord()
	{
		_startPos = Input.mousePosition;
	}

	private void EndRecord()
	{
		Vector2 vector = (Vector2)Input.mousePosition - _startPos;
		float num = Mathf.Atan(vector.y / vector.x) / MathF.PI * 180f;
		if (vector.x < 0f)
		{
			num += 180f;
		}
		else if (vector.x >= 0f && vector.y < 0f)
		{
			num += 360f;
		}
		int num2 = 0;
		num2 = ((num >= 45f && num < 135f) ? 1 : ((num >= 135f && num < 225f) ? 3 : ((!(num >= 225f) || !(num < 315f)) ? 4 : 2)));
		Singleton<SignalManager>.Get().Find<Signal_Flush_LeisureGame_Klotski_MoveChessMan>()?.Invoke(num2, _posiInfo, _index);
	}
}
