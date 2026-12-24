namespace VGame.YIUI
{
	public static class InputFieldHelper
	{
		public static void SetContentTypeByParameterType(System.Type parameterType, TMP_InputField inputField)
		{
			int num = 7;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (!(UnityEngine.Object)(inputField) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					return;
				case 13:
					if (!(parameterType == typeof(short)))
					{
						num = 12;
						break;
					}
					goto IL_01ed;
				case 5:
					if (!(parameterType == typeof(double)))
					{
						num = 16;
						break;
					}
					goto IL_0055;
				default:
					if (parameterType == null)
					{
						return;
					}
					num = 6;
					break;
				case 4:
				{
					System.Type underlyingType = Nullable.GetUnderlyingType(parameterType);
					if (underlyingType != null)
					{
						parameterType = underlyingType;
					}
					num = 8;
					break;
				}
				case 2:
					num = ((parameterType == typeof(char)) ? 0 : 15);
					break;
				case 11:
					((TMP_InputField)(inputField)).contentType = (TMP_InputField.ContentType)(ExprUtility.Multiply((-1691519837), (0)));
					return;
				case 14:
					((TMP_InputField)(inputField)).contentType = (TMP_InputField.ContentType)(3);
					return;
				case 12:
					if (parameterType == typeof(byte))
					{
						goto IL_01ed;
					}
					num = 9;
					break;
				case 1:
					if (!(parameterType == typeof(long)))
					{
						num = 13;
						break;
					}
					goto IL_01ed;
				case 9:
					if (!(parameterType == typeof(float)))
					{
						num = 5;
						break;
					}
					goto IL_0055;
				case 8:
					if (!(parameterType == typeof(int)))
					{
						num = 1;
						break;
					}
					goto IL_01ed;
				case 0:
					((TMP_InputField)(inputField)).contentType = (TMP_InputField.ContentType)(4);
					((TMP_InputField)(inputField)).characterLimit = (1);
					return;
				case 3:
					((TMP_InputField)(inputField)).contentType = (TMP_InputField.ContentType)(2);
					return;
				case 16:
					if (!(parameterType == typeof(decimal)))
					{
						num = 2;
						break;
					}
					goto IL_0055;
				case 15:
					num = ((!(parameterType == typeof(string))) ? 10 : 11);
					break;
				case 10:
					{
						((TMP_InputField)(inputField)).contentType = (TMP_InputField.ContentType)(0);
						return;
					}
					IL_01ed:
					num = 3;
					break;
					IL_0055:
					num = 14;
					break;
				}
			}
		}
	}
}
