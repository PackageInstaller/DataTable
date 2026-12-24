namespace VGame.UniScript.Impl
{
	public class CT_CheckFSMEventTemplateHandler : AConditionTaskHandler<CT_CheckFSMEventTemplate>
	{
		protected override bool OnCheck(CT_CheckFSMEventTemplate task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000c;
			}
			goto IL_01bd;
			IL_01bd:
			num = 9;
			goto IL_000c;
			IL_000c:
			CT_CheckFSMEventTemplate cT_CheckFSMEventTemplate2 = default;
			int num4 = default;
			FSMComponent fSMComponent = default;
			Unit unit = default;
			CVKeyTemplate cVKeyTemplate = default;
			EInputKey eInputKey = default;
			EInputKey[] array = default;
			int num2 = default;
			while (true)
			{
				CT_CheckFSMEventTemplate cT_CheckFSMEventTemplate;
				int num3;
				switch (num)
				{
				case 10:
					cT_CheckFSMEventTemplate2.hitFSMEvent = (EInputKey)num4;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					fSMComponent = ((Entity)(unit)).GetComponent<FSMComponent>();
					cVKeyTemplate = ((TbVKeyTemplate)(((Tables)(CfgManager.tables)).TbVKeyTemplate)).GetOrDefault((task.templateID));
					num = ((cVKeyTemplate == null) ? 8 : 11);
					continue;
				case 9:
					unit = ((Task)(task)).Agent<Unit>();
					if (unit != null)
					{
						num = 0;
						continue;
					}
					goto IL_0199;
				case 7:
					eInputKey = array[num2];
					num = (((FSMComponent)(fSMComponent)).HasManualCondition((EInputKey)((int)eInputKey)) ? 6 : 4);
					continue;
				case 1:
					cT_CheckFSMEventTemplate = cT_CheckFSMEventTemplate2;
					num3 = TraceRt.WI((num4), (ExprUtility.Xor((682243355), (1073378947))));
					goto IL_0203;
				case 2:
					if (num2 < array.Length)
					{
						num = 7;
						continue;
					}
					goto IL_0199;
				case 11:
					array = ((CVKeyTemplate)(cVKeyTemplate)).VkeyElements;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0048;
				case 6:
					cT_CheckFSMEventTemplate = task;
					num3 = (int)eInputKey;
					if (TraceRt.On)
					{
						num4 = num3;
						cT_CheckFSMEventTemplate2 = cT_CheckFSMEventTemplate;
						num = 1;
						continue;
					}
					goto IL_0203;
				case 8:
					return (byte)(0) != 0;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0048;
				case 5:
					{
						return (byte)(0) != 0;
					}
					IL_0048:
					num = 2;
					continue;
					IL_0203:
					num4 = num3;
					cT_CheckFSMEventTemplate2 = cT_CheckFSMEventTemplate;
					num = 10;
					continue;
					IL_0199:
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((378803996));
			goto IL_01bd;
		}

		protected override void OnCheckTrue(CT_CheckFSMEventTemplate task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_0089;
			IL_0089:
			num = 1;
			goto IL_000b;
			IL_000b:
			FSMComponent fSMComponent = default;
			Unit unit = default;
			CT_CheckFSMEventTemplate cT_CheckFSMEventTemplate2 = default;
			int num3 = default;
			while (true)
			{
				CT_CheckFSMEventTemplate cT_CheckFSMEventTemplate;
				int num2;
				switch (num)
				{
				case 0:
					fSMComponent = ((Entity)(unit)).GetComponent<FSMComponent>();
					if (task.hitFSMEvent != (EInputKey)(20000))
					{
						num = 3;
						continue;
					}
					return;
				case 4:
					cT_CheckFSMEventTemplate = cT_CheckFSMEventTemplate2;
					num2 = TraceRt.WI((num3), (302972079));
					goto IL_0131;
				case 6:
					unit = ((Task)(task)).Agent<Unit>();
					if (unit != null)
					{
						num = 0;
						continue;
					}
					return;
				case 3:
					((FSMComponent)(fSMComponent)).ClearManualCondition((EInputKey)((int)task.hitFSMEvent));
					cT_CheckFSMEventTemplate = task;
					num2 = ExprUtility.Add((-2031459901), (2031479901));
					if (TraceRt.On)
					{
						num3 = num2;
						cT_CheckFSMEventTemplate2 = cT_CheckFSMEventTemplate;
						num = 4;
						continue;
					}
					goto IL_0131;
				case 5:
					cT_CheckFSMEventTemplate2.hitFSMEvent = (EInputKey)num3;
					return;
				case 1:
					{
						if (((Task)(task)).ownerSystem is UniFSM)
						{
							num = 6;
							continue;
						}
						return;
					}
					IL_0131:
					num3 = num2;
					cT_CheckFSMEventTemplate2 = cT_CheckFSMEventTemplate;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((229955970));
			goto IL_0089;
		}
	}
}
