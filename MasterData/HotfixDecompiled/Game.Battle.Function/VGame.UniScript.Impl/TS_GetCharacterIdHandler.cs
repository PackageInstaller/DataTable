namespace VGame.UniScript.Impl
{
	public class TS_GetCharacterIdHandler : AFlowNodeHandler<TS_GetCharacterId>
	{
		public override void RegisterPorts(TS_GetCharacterId flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003a;
			IL_003a:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((FlowNode)(flowNode)).AddValueOutput((string)("ConfigId"), (ValueHandler<int>)((ValueHandler<int>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 1;
						goto IL_0008;
					}
					goto IL_005f;
					IL_005f:
					num2 = 0;
					goto IL_0008;
					IL_0008:
					Unit unit = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							unit = ((ATargetScriptBase)(flowNode)).Owner<Unit>();
							if (unit != null)
							{
								goto IL_006f;
							}
							return -1;
						case 2:
							return ((Unit)(unit)).ConfigId;
						}
						break;
						IL_006f:
						num2 = 2;
					}
					TraceRt.E0((243032499));
					goto IL_005f;
				})), (string)(""));
				((FlowNode)(flowNode)).AddValueOutput((string)("IpId"), (ValueHandler<IPCharacterEnum>)((ValueHandler<IPCharacterEnum>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 1;
						goto IL_0008;
					}
					goto IL_00b3;
					IL_00b3:
					num2 = 2;
					goto IL_0008;
					IL_0008:
					Unit unit = default;
					CCharacter cCharacter = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							unit = ((ATargetScriptBase)(flowNode)).Owner<Unit>();
							if (unit != null)
							{
								num2 = 3;
								continue;
							}
							goto IL_00a8;
						case 3:
							cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetOrDefault((((Unit)(unit)).ConfigId)) as CCharacter;
							if (cCharacter != null)
							{
								num2 = 4;
								continue;
							}
							goto IL_00a8;
						case 4:
							return ((CCharacter)(cCharacter)).IpId;
						case 0:
							{
								return (IPCharacterEnum)(0);
							}
							IL_00a8:
							num2 = 0;
							continue;
						}
						break;
					}
					TraceRt.E0((498367514));
					goto IL_00b3;
				})), (string)(""));
				((FlowNode)(flowNode)).AddValueOutput((string)("TeamCode"), (ValueHandler<int>)((ValueHandler<int>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 1;
						goto IL_0008;
					}
					goto IL_0050;
					IL_0050:
					num2 = 2;
					goto IL_0008;
					IL_0008:
					Unit unit = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							return ((Unit)(unit)).TeamCode;
						case 2:
							unit = ((ATargetScriptBase)(flowNode)).Owner<Unit>();
							if (unit != null)
							{
								goto IL_0058;
							}
							return -1;
						}
						break;
						IL_0058:
						num2 = 0;
					}
					TraceRt.E0((333775025 ^ 0x1EE78B8F));
					goto IL_0050;
				})), (string)(""));
				return;
			}
			TraceRt.E0((506634630));
			goto IL_003a;
		}
	}
}
