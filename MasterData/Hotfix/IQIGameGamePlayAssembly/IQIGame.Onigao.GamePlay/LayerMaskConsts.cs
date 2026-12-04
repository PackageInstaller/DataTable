using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public static class LayerMaskConsts
{
	public static readonly int Layer_Ground = 1 << LayerMask.NameToLayer("Ground");

	public static readonly int Layer_Character = 1 << LayerMask.NameToLayer("Character");

	public static readonly int Layer_Entity = 1 << LayerMask.NameToLayer("Entity");

	public static readonly int Layer_Wall = 1 << LayerMask.NameToLayer("Wall");

	public static readonly int Layer_UI = 1 << LayerMask.NameToLayer("UI");

	public static readonly int Layer_UIModel = 1 << LayerMask.NameToLayer("UIModel");

	public static readonly int Layer_ImportantEntity = 1 << LayerMask.NameToLayer("ImportantEntity");
}
