using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class BattleMask : HotBehaviour
{
	private List<IDarkAndLit> _willDarkElments = new List<IDarkAndLit>();

	private List<IDarkAndLit> _willLitElements = new List<IDarkAndLit>();

	public static Color MASK_COLOR = new Color(0.41f, 0.41f, 0.41f, 1f);

	public static Color FOW_DARK_COLOR = new Color(0.1f, 0.1f, 0.1f, 1f);

	public static Color UNIT_MASK_COLOR = new Color(0.55f, 0.55f, 0.55f, 1f);

	public static Color MASK_WATER_COLOR = new Color(0.0235f, 0.0862f, 0.1215f);

	public static Color MASK_DENGEROUS_COLOR = new Color(0.5f, 0.5f, 0.5f, 1f);

	private MaterialPropertyBlock _block = new MaterialPropertyBlock();

	public static BattleMask inst
	{
		[CompilerGenerated]
		get
		{
			return MapCtrl.inst.battleMask;
		}
	}

	public MaterialPropertyBlock prop
	{
		[CompilerGenerated]
		get
		{
			return _block;
		}
	}

	public void InitMaskColor()
	{
		try
		{
			BattleMaskAdjust battleMaskAdjust = BattleMaskAdjust.Load();
			MASK_COLOR = new Color(battleMaskAdjust.mapGridDark, battleMaskAdjust.mapGridDark, battleMaskAdjust.mapGridDark, 1f);
			MASK_DENGEROUS_COLOR = new Color(battleMaskAdjust.dengerousDark, battleMaskAdjust.dengerousDark, battleMaskAdjust.dengerousDark, 1f);
			float num = ((battleMaskAdjust.battleUnitDark != 0.5f) ? battleMaskAdjust.battleUnitDark : 0.51f);
			UNIT_MASK_COLOR = new Color(num, num, num, 1f);
		}
		catch (Exception ex)
		{
			Debug.LogError("加载 BattleMaskAdjust 出错,遮罩颜色值取默认值,错误信息:" + ex.ToString());
		}
	}

	public void CancelPrepareDark(IDarkAndLit e)
	{
		_willDarkElments.Remove(e);
	}

	public void CancelPrepareLit(IDarkAndLit e)
	{
		_willLitElements.Remove(e);
	}

	public void PrepareDark(IDarkAndLit e)
	{
		_willDarkElments.Add(e);
	}

	public void PrepareLit(IDarkAndLit e)
	{
		_willLitElements.Add(e);
	}

	public void Bake()
	{
		for (int i = 0; i < _willDarkElments.Count; i++)
		{
			_willDarkElments.get_Item(i).Dark(_block);
		}
		for (int j = 0; j < _willLitElements.Count; j++)
		{
			_willLitElements.get_Item(j).Lit(_block);
		}
	}

	public void BakeWithActor(IDarkAndLit actor)
	{
		inst.PrepareLit(actor);
		BaseUnitView baseUnitView = (BaseUnitView)actor;
		baseUnitView?.IgnoreAreadyActed(ignore: true);
		inst.Bake();
		baseUnitView?.IgnoreAreadyActed(ignore: false);
	}

	public void Revert()
	{
		for (int num = _willDarkElments.Count - 1; num >= 0; num--)
		{
			_willDarkElments.get_Item(num).Lit(_block);
			_willDarkElments.RemoveAt(num);
		}
		for (int num2 = _willLitElements.Count - 1; num2 >= 0; num2--)
		{
			_willLitElements.RemoveAt(num2);
		}
	}

	public void Change(float mapGridDark, float unitDark)
	{
		MASK_COLOR = new Color(mapGridDark, mapGridDark, mapGridDark, 1f);
		UNIT_MASK_COLOR = new Color(unitDark, unitDark, unitDark, 1f);
		Bake();
		List<IDarkAndLit> curSelectGrids = SelectGridManager.inst.GetCurSelectGrids();
		for (int i = 0; i < curSelectGrids.Count; i++)
		{
			curSelectGrids.get_Item(i).Lit(_block);
		}
	}
}
