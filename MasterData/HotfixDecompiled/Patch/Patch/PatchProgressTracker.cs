namespace Patch
{
	public class PatchProgressTracker
	{
		public const int StepPufferInit = 1001;

		public const int StepPufferRestore = 1002;

		public const int StepPufferDownload = 1003;

		public const int StepDiffApply = 2001;

		public const int StepCatalogLoad = 2002;

		public const float NoRatio = -1f;

		private const float StageCeiling = 1f;

		private const float StallThreshold = 2f;

		private const float CrawlLerpPerSecond = 0.25f;

		private const float StepCrawlCap = 0.95f;

		private const float DisplayLerpPerSecond = 6f;

		private const float DisplayMinStepPerSecond = 0.02f;

		private const float MaxTickDelta = 0.1f;

		private const int NoStep = int.MinValue;

		private readonly Dictionary<int, PatchStepWeight> stepWeights = new Dictionary<int, PatchStepWeight>();

		private PatchProgressStage stage;

		private float target;

		private float display;

		private int currentStep = int.MinValue;

		private float stepBase;

		private float stepSpan = 1f;

		private float stepRatio = -1f;

		private float stalledSeconds;

		public PatchProgressStage Stage
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(517))
				{
					return WrappersManagerImpl.GetPatch(517).__Gen_Wrap_114(this);
				}
				return stage;
			}
		}

		public float Display
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(515))
				{
					return WrappersManagerImpl.GetPatch(515).__Gen_Wrap_69(this);
				}
				return display;
			}
		}

		public float Target
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(622))
				{
					return WrappersManagerImpl.GetPatch(622).__Gen_Wrap_69(this);
				}
				return target;
			}
		}

		public bool IsStalled
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(519))
				{
					return WrappersManagerImpl.GetPatch(519).__Gen_Wrap_14(this);
				}
				return stalledSeconds > 2f;
			}
		}

		public void ConfigureStep(int stepId, float stepBase, float stepSpan)
		{
			if (WrappersManagerImpl.IsPatched(402))
			{
				WrappersManagerImpl.GetPatch(402).__Gen_Wrap_98(this, stepId, stepBase, stepSpan);
			}
			else
			{
				stepWeights[stepId] = new PatchStepWeight(stepBase, stepSpan);
			}
		}

		public void EnterStage(PatchProgressStage next)
		{
			if (WrappersManagerImpl.IsPatched(469))
			{
				WrappersManagerImpl.GetPatch(469).__Gen_Wrap_106(this, next);
			}
			else if (next != PatchProgressStage.None && next != stage)
			{
				stage = next;
				target = 0f;
				display = 0f;
				CloseCurrentStep();
				MarkAlive();
			}
		}

		public void BeginRound()
		{
			if (WrappersManagerImpl.IsPatched(392))
			{
				WrappersManagerImpl.GetPatch(392).__Gen_Wrap_4(this);
				return;
			}
			stage = PatchProgressStage.None;
			target = 0f;
			display = 0f;
			CloseCurrentStep();
			MarkAlive();
		}

		public void ReportStep(int stepId, float ratio01)
		{
			if (WrappersManagerImpl.IsPatched(470))
			{
				WrappersManagerImpl.GetPatch(470).__Gen_Wrap_109(this, stepId, ratio01);
				return;
			}
			if (stepId != currentStep)
			{
				OpenStep(stepId);
			}
			stepRatio = ratio01;
			if (ratio01 >= 0f)
			{
				SetTarget(stepBase + stepSpan * Mathf.Clamp01(ratio01));
				MarkAlive();
			}
		}

		public void CompleteStage()
		{
			if (WrappersManagerImpl.IsPatched(476))
			{
				WrappersManagerImpl.GetPatch(476).__Gen_Wrap_4(this);
				return;
			}
			if (stage == PatchProgressStage.None)
			{
				EnterStage(PatchProgressStage.Prepare);
			}
			SetTarget(1f);
			display = target;
			MarkAlive();
		}

		public void Tick(float deltaTime)
		{
			if (WrappersManagerImpl.IsPatched(514))
			{
				WrappersManagerImpl.GetPatch(514).__Gen_Wrap_113(this, deltaTime);
			}
			else
			{
				if (deltaTime <= 0f)
				{
					return;
				}
				deltaTime = Mathf.Min(deltaTime, 0.1f);
				stalledSeconds += deltaTime;
				if (stalledSeconds > 2f)
				{
					float num = Mathf.Min(1f, stepBase + stepSpan * 0.95f);
					if (stepRatio >= 0f)
					{
						num = Mathf.Min(num, stepBase + stepSpan * Mathf.Clamp01(stepRatio));
					}
					if (target < num)
					{
						target += (num - target) * 0.25f * deltaTime;
					}
				}
				float num2 = target - display;
				if (num2 > 0f)
				{
					float num3 = Mathf.Max(num2 * 6f, 0.02f) * deltaTime;
					display = Mathf.Min(target, display + num3);
				}
			}
		}

		public static string GetStageName(PatchProgressStage s)
		{
			if (WrappersManagerImpl.IsPatched(621))
			{
				return WrappersManagerImpl.GetPatch(621).__Gen_Wrap_133(s);
			}
			return s switch
			{
				PatchProgressStage.Prepare => "准备", 
				PatchProgressStage.Download => "下载", 
				PatchProgressStage.Extract => "解压", 
				PatchProgressStage.Finalize => "收尾", 
				_ => "未开始", 
			};
		}

		private void OpenStep(int stepId)
		{
			if (WrappersManagerImpl.IsPatched(471))
			{
				WrappersManagerImpl.GetPatch(471).__Gen_Wrap_108(this, stepId);
				return;
			}
			currentStep = stepId;
			stepRatio = -1f;
			if (stepWeights.TryGetValue(stepId, out var value))
			{
				stepBase = value.Base;
				stepSpan = value.Span;
			}
			else
			{
				stepBase = 0f;
				stepSpan = 1f;
			}
			SetTarget(stepBase);
			MarkAlive();
		}

		private void CloseCurrentStep()
		{
			if (WrappersManagerImpl.IsPatched(393))
			{
				WrappersManagerImpl.GetPatch(393).__Gen_Wrap_4(this);
				return;
			}
			currentStep = int.MinValue;
			stepBase = 0f;
			stepSpan = 1f;
			stepRatio = -1f;
		}

		private bool SetTarget(float value)
		{
			if (WrappersManagerImpl.IsPatched(472))
			{
				return WrappersManagerImpl.GetPatch(472).__Gen_Wrap_107(this, value);
			}
			value = Mathf.Clamp01(value);
			if (value <= target)
			{
				return false;
			}
			target = value;
			return true;
		}

		private void MarkAlive()
		{
			if (WrappersManagerImpl.IsPatched(394))
			{
				WrappersManagerImpl.GetPatch(394).__Gen_Wrap_4(this);
			}
			else
			{
				stalledSeconds = 0f;
			}
		}
	}
}
