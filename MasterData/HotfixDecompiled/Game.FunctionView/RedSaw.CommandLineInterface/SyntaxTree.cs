namespace RedSaw.CommandLineInterface
{
	public class SyntaxTree
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<SyntaxTree, string> <>9__10_0;

			internal string <get_DebugInfo>b__10_0(SyntaxTree x)
			{
				return ((SyntaxTree)(x)).DebugInfo;
			}
		}

		public readonly string data;

		public readonly SyntaxTreeCode opcode;

		public readonly SyntaxTree[] children;

		public SyntaxTree L => children[ExprUtility.Multiply((-1691519837), (0))];

		public SyntaxTree R => children[1];

		public bool IsLeaf => (nint)children.LongLength == 0;

		public string DebugInfo
		{
			get
			{
				int num = 57;
				SyntaxTree syntaxTree12 = default;
				string[] array22 = default;
				string[] array23 = default;
				int num11 = default;
				object obj48 = default;
				SyntaxTree syntaxTree6 = default;
				int num6 = default;
				string[] array13 = default;
				string[] array11 = default;
				SyntaxTree syntaxTree16 = default;
				object obj56 = default;
				object obj55 = default;
				object obj51 = default;
				object obj53 = default;
				object obj38 = default;
				object obj40 = default;
				SyntaxTree syntaxTree21 = default;
				object obj21 = default;
				SyntaxTree syntaxTree7 = default;
				object obj31 = default;
				object obj29 = default;
				object obj18 = default;
				object obj17 = default;
				Func<SyntaxTree, string> func = default;
				SyntaxTree[] array = default;
				object obj10 = default;
				object obj9 = default;
				object obj60 = default;
				SyntaxTree syntaxTree17 = default;
				SyntaxTree syntaxTree22 = default;
				object obj62 = default;
				SyntaxTree syntaxTree19 = default;
				string[] array20 = default;
				string[] array19 = default;
				int num10 = default;
				object obj42 = default;
				SyntaxTree syntaxTree5 = default;
				int num4 = default;
				string[] array9 = default;
				string[] array7 = default;
				string[] array16 = default;
				string[] array15 = default;
				int num8 = default;
				object obj2 = default;
				object obj47 = default;
				SyntaxTree syntaxTree = default;
				object obj43 = default;
				object obj44 = default;
				object obj45 = default;
				SyntaxTree syntaxTree2 = default;
				SyntaxTree syntaxTree4 = default;
				SyntaxTree syntaxTree9 = default;
				object obj23 = default;
				object obj24 = default;
				object obj25 = default;
				string[] array4 = default;
				string[] array5 = default;
				int num2 = default;
				object obj22 = default;
				object obj16 = default;
				object obj12 = default;
				object obj13 = default;
				object obj14 = default;
				object obj4 = default;
				object obj5 = default;
				object obj6 = default;
				while (true)
				{
					object obj49;
					object obj11;
					object obj50;
					object obj52;
					object obj54;
					object obj37;
					object obj39;
					object obj41;
					object obj33;
					object obj34;
					object obj35;
					object obj19;
					object obj20;
					SyntaxTree[] array2;
					Func<SyntaxTree, string> func2;
					object obj7;
					object obj57;
					object obj8;
					string[] array17;
					string[] array18;
					int num9;
					object obj36;
					object obj;
					object obj3;
					string[] array10;
					string[] array12;
					int num5;
					object obj27;
					object obj28;
					object obj30;
					object obj32;
					string[] array6;
					string[] array8;
					int num3;
					object obj26;
					switch (num)
					{
					case 22:
						return data;
					case 44:
						obj49 = ((SyntaxTree)(syntaxTree12)).DebugInfo;
						goto IL_0778;
					case 30:
					{
						string[] array21 = array22;
						array23[num11] = (string)obj48;
						array21[1] = ".";
						int num12 = 2;
						SyntaxTree syntaxTree14 = ((SyntaxTree)(this)).R;
						if (syntaxTree14 == null)
						{
							syntaxTree6 = syntaxTree14;
							num6 = num12;
							array13 = array21;
							array11 = array21;
							num = 56;
						}
						else
						{
							syntaxTree6 = syntaxTree14;
							num6 = num12;
							array13 = array21;
							array11 = array21;
							num = 51;
						}
						continue;
					}
					case 27:
						obj11 = ((SyntaxTree)(syntaxTree16)).DebugInfo;
						goto IL_08d7;
					case 49:
						return (string)obj56 + (string)obj55;
					case 31:
						obj50 = obj51;
						obj52 = obj53;
						obj54 = null;
						goto IL_0801;
					case 53:
						return ToString();
					case 11:
						obj37 = obj38;
						obj39 = obj40;
						obj41 = ((SyntaxTree)(syntaxTree21)).DebugInfo;
						goto IL_06f9;
					case 14:
					{
						object obj58 = obj21;
						SyntaxTree syntaxTree20 = ((SyntaxTree)(this)).R;
						if (syntaxTree20 == null)
						{
							syntaxTree7 = syntaxTree20;
							obj31 = ":";
							obj29 = obj58;
							num = 32;
						}
						else
						{
							syntaxTree7 = syntaxTree20;
							obj31 = ":";
							obj29 = obj58;
							num = 38;
						}
						continue;
					}
					default:
						num = opcode switch
						{
							SyntaxTreeCode.OP_INDEX => 46, 
							SyntaxTreeCode.FACTOR_PARAMS => 20, 
							SyntaxTreeCode.FACTOR_FLOAT => 48, 
							SyntaxTreeCode.FACTOR_INPUT => 33, 
							SyntaxTreeCode.FACTOR_TRUE => 4, 
							SyntaxTreeCode.OP_DOT => 25, 
							SyntaxTreeCode.FACTOR_FALSE => 28, 
							SyntaxTreeCode.FACTOR_INT => 26, 
							SyntaxTreeCode.OP_CALL => 45, 
							SyntaxTreeCode.OP_CVT => 8, 
							SyntaxTreeCode.FACTOR_STRING => 40, 
							SyntaxTreeCode.FACTOR_NULL => 22, 
							SyntaxTreeCode.OP_ASSIGN => 21, 
							SyntaxTreeCode.OP_SET_FIELD => 15, 
							SyntaxTreeCode.FACTOR_ID => 34, 
							_ => 53, 
						};
						continue;
					case 28:
						return data;
					case 46:
					{
						SyntaxTree syntaxTree11 = ((SyntaxTree)(this)).L;
						if (syntaxTree11 == null)
						{
							syntaxTree12 = syntaxTree11;
							num = 18;
						}
						else
						{
							syntaxTree12 = syntaxTree11;
							num = 44;
						}
						continue;
					}
					case 33:
						return ZString.Concat((string)("?"), (string)(data));
					case 41:
						obj33 = obj18;
						obj34 = obj17;
						obj35 = null;
						goto IL_07a7;
					case 20:
						obj19 = "({0})";
						obj20 = ", ";
						array2 = children;
						func2 = <>c.<>9__10_0;
						if (func2 == null)
						{
							func = func2;
							array = array2;
							obj10 = obj20;
							obj9 = obj19;
							num = 10;
							continue;
						}
						break;
					case 17:
					{
						object obj63 = obj60;
						SyntaxTree syntaxTree25 = ((SyntaxTree)(this)).R;
						if (syntaxTree25 == null)
						{
							syntaxTree17 = syntaxTree25;
							obj53 = " = ";
							obj51 = obj63;
							num = 31;
						}
						else
						{
							syntaxTree17 = syntaxTree25;
							obj53 = " = ";
							obj51 = obj63;
							num = 19;
						}
						continue;
					}
					case 45:
					{
						SyntaxTree syntaxTree24 = ((SyntaxTree)(this)).L;
						if (syntaxTree24 == null)
						{
							syntaxTree22 = syntaxTree24;
							num = 9;
						}
						else
						{
							syntaxTree22 = syntaxTree24;
							num = 35;
						}
						continue;
					}
					case 0:
						obj7 = null;
						goto IL_06ca;
					case 36:
					{
						object obj61 = obj62;
						SyntaxTree syntaxTree23 = ((SyntaxTree)(this)).R;
						if (syntaxTree23 == null)
						{
							syntaxTree21 = syntaxTree23;
							obj40 = ".";
							obj38 = obj61;
							num = 13;
						}
						else
						{
							syntaxTree21 = syntaxTree23;
							obj40 = ".";
							obj38 = obj61;
							num = 11;
						}
						continue;
					}
					case 10:
						obj19 = obj9;
						obj20 = obj10;
						array2 = array;
						func2 = (<>c.<>9__10_0 = (SyntaxTree x) => ((SyntaxTree)(x)).DebugInfo);
						break;
					case 37:
						obj57 = ((SyntaxTree)(syntaxTree19)).DebugInfo;
						goto IL_07d2;
					case 35:
						obj8 = ((SyntaxTree)(syntaxTree22)).DebugInfo;
						goto IL_0724;
					case 29:
					{
						string[] array24 = array20;
						array19[num10] = (string)obj42;
						array24[3] = " = ";
						int num13 = 4;
						SyntaxTree obj59 = children[2];
						if (obj59 == null)
						{
							syntaxTree5 = obj59;
							num4 = num13;
							array9 = array24;
							array7 = array24;
							num = 52;
						}
						else
						{
							syntaxTree5 = obj59;
							num4 = num13;
							array9 = array24;
							array7 = array24;
							num = 50;
						}
						continue;
					}
					case 21:
					{
						SyntaxTree syntaxTree18 = ((SyntaxTree)(this)).L;
						if (syntaxTree18 == null)
						{
							syntaxTree19 = syntaxTree18;
							num = 43;
						}
						else
						{
							syntaxTree19 = syntaxTree18;
							num = 37;
						}
						continue;
					}
					case 42:
						array17 = array16;
						array18 = array15;
						num9 = num8;
						obj36 = null;
						goto IL_0838;
					case 18:
						obj49 = null;
						goto IL_0778;
					case 43:
						obj57 = null;
						goto IL_07d2;
					case 47:
						obj = obj2;
						obj3 = null;
						goto IL_074f;
					case 19:
						obj50 = obj51;
						obj52 = obj53;
						obj54 = ((SyntaxTree)(syntaxTree17)).DebugInfo;
						goto IL_0801;
					case 8:
					{
						SyntaxTree syntaxTree15 = ((SyntaxTree)(this)).L;
						if (syntaxTree15 == null)
						{
							syntaxTree16 = syntaxTree15;
							num = 3;
						}
						else
						{
							syntaxTree16 = syntaxTree15;
							num = 27;
						}
						continue;
					}
					case 40:
						return data;
					case 34:
						return ZString.Concat((string)("@"), (string)(data));
					case 24:
					{
						object obj46 = obj47;
						SyntaxTree syntaxTree13 = ((SyntaxTree)(this)).R;
						if (syntaxTree13 == null)
						{
							syntaxTree = syntaxTree13;
							obj2 = obj46;
							num = 47;
						}
						else
						{
							syntaxTree = syntaxTree13;
							obj2 = obj46;
							num = 7;
						}
						continue;
					}
					case 23:
						return (string)obj43 + (string)obj44 + (string)obj45;
					case 56:
						array10 = array11;
						array12 = array13;
						num5 = num6;
						obj27 = null;
						goto IL_0871;
					case 25:
					{
						SyntaxTree syntaxTree10 = ((SyntaxTree)(this)).L;
						if (syntaxTree10 == null)
						{
							syntaxTree2 = syntaxTree10;
							num = 0;
						}
						else
						{
							syntaxTree2 = syntaxTree10;
							num = 12;
						}
						continue;
					}
					case 13:
						obj37 = obj38;
						obj39 = obj40;
						obj41 = null;
						goto IL_06f9;
					case 1:
						obj33 = obj18;
						obj34 = obj17;
						obj35 = ((SyntaxTree)(syntaxTree4)).DebugInfo;
						goto IL_07a7;
					case 16:
						array17 = array16;
						array18 = array15;
						num9 = num8;
						obj36 = ((SyntaxTree)(syntaxTree9)).DebugInfo;
						goto IL_0838;
					case 32:
						obj28 = obj29;
						obj30 = obj31;
						obj32 = null;
						goto IL_0906;
					case 15:
					{
						string[] array14 = new string[5];
						int num7 = ExprUtility.Multiply((-1691519837), (0));
						SyntaxTree syntaxTree8 = ((SyntaxTree)(this)).L;
						if (syntaxTree8 == null)
						{
							syntaxTree9 = syntaxTree8;
							num8 = num7;
							array15 = array14;
							array16 = array14;
							num = 42;
						}
						else
						{
							syntaxTree9 = syntaxTree8;
							num8 = num7;
							array15 = array14;
							array16 = array14;
							num = 16;
						}
						continue;
					}
					case 52:
						array6 = array7;
						array8 = array9;
						num3 = num4;
						obj26 = null;
						goto IL_08aa;
					case 38:
						obj28 = obj29;
						obj30 = obj31;
						obj32 = ((SyntaxTree)(syntaxTree7)).DebugInfo;
						goto IL_0906;
					case 26:
						return data;
					case 51:
						array10 = array11;
						array12 = array13;
						num5 = num6;
						obj27 = ((SyntaxTree)(syntaxTree6)).DebugInfo;
						goto IL_0871;
					case 50:
						array6 = array7;
						array8 = array9;
						num3 = num4;
						obj26 = ((SyntaxTree)(syntaxTree5)).DebugInfo;
						goto IL_08aa;
					case 5:
						return (string)obj23 + (string)obj24 + (string)obj25 + "]";
					case 55:
					{
						string[] array3 = array4;
						array5[num2] = (string)obj22;
						return string.Concat(array3);
					}
					case 2:
					{
						object obj15 = obj16;
						SyntaxTree syntaxTree3 = ((SyntaxTree)(this)).R;
						if (syntaxTree3 == null)
						{
							syntaxTree4 = syntaxTree3;
							obj17 = "[";
							obj18 = obj15;
							num = 41;
						}
						else
						{
							syntaxTree4 = syntaxTree3;
							obj17 = "[";
							obj18 = obj15;
							num = 1;
						}
						continue;
					}
					case 39:
						return (string)obj12 + (string)obj13 + (string)obj14;
					case 3:
						obj11 = null;
						goto IL_08d7;
					case 6:
						return ZString.Format((string)(obj9), (string)(ZString.Join((string)(obj10), (IEnumerable<string>)(((IEnumerable<SyntaxTree>)(array)).Select((Func<SyntaxTree, string>)(func))))));
					case 4:
						return data;
					case 9:
						obj8 = null;
						goto IL_0724;
					case 48:
						return data + "f";
					case 12:
						obj7 = ((SyntaxTree)(syntaxTree2)).DebugInfo;
						goto IL_06ca;
					case 54:
						return (string)obj4 + (string)obj5 + (string)obj6;
					case 7:
						{
							obj = obj2;
							obj3 = ((SyntaxTree)(syntaxTree)).DebugInfo;
							goto IL_074f;
						}
						IL_08d7:
						obj21 = obj11;
						num = 14;
						continue;
						IL_08aa:
						obj22 = obj26;
						num2 = num3;
						array5 = array8;
						array4 = array6;
						num = 55;
						continue;
						IL_07a7:
						obj25 = obj35;
						obj24 = obj34;
						obj23 = obj33;
						num = 5;
						continue;
						IL_0906:
						obj14 = obj32;
						obj13 = obj30;
						obj12 = obj28;
						num = 39;
						continue;
						IL_0871:
						obj42 = obj27;
						num10 = num5;
						array19 = array12;
						array20 = array10;
						num = 29;
						continue;
						IL_0778:
						obj16 = obj49;
						num = 2;
						continue;
						IL_074f:
						obj55 = obj3;
						obj56 = obj;
						num = 49;
						continue;
						IL_0838:
						obj48 = obj36;
						num11 = num9;
						array23 = array18;
						array22 = array17;
						num = 30;
						continue;
						IL_0724:
						obj47 = obj8;
						num = 24;
						continue;
						IL_07d2:
						obj60 = obj57;
						num = 17;
						continue;
						IL_06f9:
						obj45 = obj41;
						obj44 = obj39;
						obj43 = obj37;
						num = 23;
						continue;
						IL_06ca:
						obj62 = obj7;
						num = 36;
						continue;
						IL_0801:
						obj6 = obj54;
						obj5 = obj52;
						obj4 = obj50;
						num = 54;
						continue;
					}
					func = func2;
					array = array2;
					obj10 = obj20;
					obj9 = obj19;
					num = 6;
				}
			}
		}

		public SyntaxTree(SyntaxTreeCode opcode, string data)
		{
			this.opcode = opcode;
			this.data = data;
			children = Array.Empty<SyntaxTree>();
		}

		public SyntaxTree(SyntaxTreeCode opcode, string data, SyntaxTree L)
		{
			this.opcode = opcode;
			this.data = data;
			SyntaxTree[] array = new SyntaxTree[ExprUtility.Xor((-2097817526), (-2097817525))];
			array[0] = L;
			children = array;
		}

		public SyntaxTree(SyntaxTreeCode opcode, string data, SyntaxTree L, SyntaxTree R)
		{
			this.opcode = opcode;
			this.data = data;
			SyntaxTree[] array = new SyntaxTree[2];
			array[0] = L;
			array[1] = R;
			children = array;
		}

		public SyntaxTree(SyntaxTreeCode opcode, string data, SyntaxTree[] children)
		{
			this.opcode = opcode;
			this.data = data;
			this.children = children;
		}

		public override string ToString()
		{
						goto __obf_state_8_default;
			__obf_state_8_0:
				if (data.Length > 0)
				{
					goto IL_003f;
				}
				goto __obf_state_8_3;
			__obf_state_8_1:
				return data;
			__obf_state_8_default:
				if (data == null)
				{
					goto __obf_state_8_0;
				}
				goto IL_003f;
			__obf_state_8_3:
				{
					return opcode.ToString();
				}
			IL_003f:
				goto __obf_state_8_1;


		}
	}
}
