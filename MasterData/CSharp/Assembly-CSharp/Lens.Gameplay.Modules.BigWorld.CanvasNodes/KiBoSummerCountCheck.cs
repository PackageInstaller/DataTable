using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Name("检查召唤是否达标(KiBo)", 0)]
[Category("Battle/KiBoPVE/Condition")]
public class KiBoSummerCountCheck : ConditionTask
{
	[Name("阵营(只能选择红蓝)", 0)]
	public ECampType campType;

	[Name("召唤数量", 0)]
	public int configCount;

	[Name("召唤ConfigId", 0)]
	public int configId;

	[Name("等待时间", 0)]
	public float configWaitTime;

	private bool isCheck;

	private float _lastTime;

	private EntityHandle _fieldEntity;

	protected override string info => "检查召唤是否达标";

	protected override string OnInit()
	{
		return base.OnInit();
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		_fieldEntity = entity;
		KiBoFieldEntity kiBoFieldEntity = _fieldEntity.GetEntity<KiBoFieldEntity>();
		RefreshLastTime();
		if (_lastTime == 0f)
		{
			kiBoFieldEntity.data.OnKiBoSummonHandler.Add(RefreshLastTime);
		}
	}

	private void RefreshLastTime()
	{
		if (!_fieldEntity.GetEntity<KiBoFieldEntity>().data.GetKiBoSummonCount(campType, configCount, configId, out _lastTime))
		{
			_lastTime = 0f;
		}
		else
		{
			_lastTime += configWaitTime;
		}
	}

	private void RefreshLastTime(KiBoSummonRecoder recoder)
	{
		if (recoder.campType == campType)
		{
			RefreshLastTime();
		}
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		_fieldEntity.GetEntity<KiBoFieldEntity>().data.OnKiBoSummonHandler.Remove(RefreshLastTime);
	}

	protected override bool OnCheck()
	{
		if (_lastTime == 0f)
		{
			return false;
		}
		if (_lastTime < TimeManager.globalTime)
		{
			return true;
		}
		return false;
	}
}
