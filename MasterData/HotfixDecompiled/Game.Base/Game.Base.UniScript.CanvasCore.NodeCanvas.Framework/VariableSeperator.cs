namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework
{
	public class VariableSeperator
	{
		public bool isEditingName
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				VariableSeperator variableSeperator = default;
				int num2 = default;
				while (true)
				{
					VariableSeperator variableSeperator2;
					int num3;
					switch (num)
					{
					case 2:
						variableSeperator2 = variableSeperator;
						num3 = TraceRt.WI((num2), (103006912));
						goto IL_0050;
					default:
						variableSeperator2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							variableSeperator = variableSeperator2;
							num = 2;
							break;
						}
						goto IL_0050;
					case 0:
						{
							variableSeperator.<isEditingName>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_0050:
						num2 = num3;
						variableSeperator = variableSeperator2;
						num = 0;
						break;
					}
				}
			}
		}
	}
}
