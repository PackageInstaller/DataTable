using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class FishDataTestTool : ScriptableObject
{
	[Header("[是否启用]")]
	public bool IsActive = true;

	[Header("滑块的参数，长按加速度")]
	public float m_blockAddSpeed = 80f;

	[Header("滑块的参数，自由落体速度")]
	public float m_blockMinusSpeed = 80f;

	[Header("滑块的参数，点击参数")]
	public float m_blockClickSpeed = 100f;

	[Header("速度为上时候，下落的加速度倍率")]
	public float m_minusSpeedRate = 2f;

	[Header("速度为下时候，上升的加速度倍率")]
	public float m_addSpeedRate = 2f;

	[Header("进度条参数，点击参数")]
	public float m_initProgress = 30f;

	[Header("进度条参数，上升的速度")]
	public float m_progressSpeed = 5f;

	[Header("进度条参数，下降的速度")]
	public float m_progressPlusSpeed = 5f;

	[Header("鱼的信息, 鱼的id")]
	public int m_fishId = 101;

	[Header("鱼的移动信息，鱼的移动id")]
	public int m_fishMoveId;

	[Header("鱼的移动信息, 鱼移动速度")]
	public bool m_fishMoveActive;

	[Header("鱼的移动信息, 鱼移动速度")]
	public int m_fishMoveSpeed = 30;

	[Header("鱼的移动信息, 鱼移动速度")]
	public int m_fishAddSpeed;

	[Header("鱼的移动信息, 总的时间,秒，不是excel里的毫秒")]
	public float m_fishTotalTime = 4f;

	[Header("鱼的移动信息, 一次移动的时间")]
	public float m_fishMoveInfoMoveTime = 2f;

	[Header("鱼的移动信息, 冷却时间，移动一次停止时间")]
	public int m_fishMoveInfoCoolTime = 2;

	private static readonly string path = "Assets/GameProject/Test/UI/UIFishTestSetting.asset";

	private static FishDataTestTool m_asset;

	public static FishDataTestTool Ins => null;
}
