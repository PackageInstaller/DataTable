namespace VGame.Battle.Model
{
	public class PuppetOwnerComponent : Entity, IAwake, IDestroy, IReset, IBattleLogicComponent
	{
		public const string KeyDefault = "Def";

		public bool bShow;

		public bool bHasEvent;

		public List<string> PuppetKeyList
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				PuppetOwnerComponent puppetOwnerComponent = default;
				List<string> list = default;
				while (true)
				{
					PuppetOwnerComponent puppetOwnerComponent2;
					List<string> list2;
					switch (num)
					{
					case 1:
						puppetOwnerComponent2 = puppetOwnerComponent;
						list2 = list;
						TraceRt.WO((list2), (ExprUtility.Add((-1966784636), (-2052393689))));
						goto IL_005a;
					default:
						puppetOwnerComponent2 = this;
						list2 = value;
						if (TraceRt.On)
						{
							list = list2;
							puppetOwnerComponent = puppetOwnerComponent2;
							num = 1;
							break;
						}
						goto IL_005a;
					case 0:
						{
							puppetOwnerComponent.<PuppetKeyList>k__BackingField = list;
							return;
						}
						IL_005a:
						list = list2;
						puppetOwnerComponent = puppetOwnerComponent2;
						num = 0;
						break;
					}
				}
			}
		}

		public Dictionary<string, PuppetInfo> PuppetDic
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				PuppetOwnerComponent puppetOwnerComponent = default;
				Dictionary<string, PuppetInfo> dictionary = default;
				while (true)
				{
					PuppetOwnerComponent puppetOwnerComponent2;
					Dictionary<string, PuppetInfo> dictionary2;
					switch (num)
					{
					case 0:
						puppetOwnerComponent2 = puppetOwnerComponent;
						dictionary2 = dictionary;
						TraceRt.WO((dictionary2), (365872889));
						goto IL_004b;
					default:
						puppetOwnerComponent2 = this;
						dictionary2 = value;
						if (TraceRt.On)
						{
							dictionary = dictionary2;
							puppetOwnerComponent = puppetOwnerComponent2;
							num = 0;
							break;
						}
						goto IL_004b;
					case 1:
						{
							puppetOwnerComponent.<PuppetDic>k__BackingField = dictionary;
							return;
						}
						IL_004b:
						dictionary = dictionary2;
						puppetOwnerComponent = puppetOwnerComponent2;
						num = 1;
						break;
					}
				}
			}
		}

		public TSVector DeltaMotionWarp
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				PuppetOwnerComponent puppetOwnerComponent = default;
				TSVector tSVector = default;
				while (true)
				{
					PuppetOwnerComponent puppetOwnerComponent2;
					TSVector tSVector2;
					switch (num)
					{
					case 1:
						puppetOwnerComponent2 = puppetOwnerComponent;
						tSVector2 = __TraceHelpers.W_TSVector((tSVector), (108112436));
						goto IL_0050;
					default:
						puppetOwnerComponent2 = this;
						tSVector2 = value;
						if (TraceRt.On)
						{
							tSVector = tSVector2;
							puppetOwnerComponent = puppetOwnerComponent2;
							num = 1;
							break;
						}
						goto IL_0050;
					case 2:
						{
							puppetOwnerComponent.<DeltaMotionWarp>k__BackingField = tSVector;
							return;
						}
						IL_0050:
						tSVector = tSVector2;
						puppetOwnerComponent = puppetOwnerComponent2;
						num = 2;
						break;
					}
				}
			}
		}
	}
}
