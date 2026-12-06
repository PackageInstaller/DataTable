using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Text))]
public class TypeTextComponent : MonoBehaviour
{
	public delegate void DBFHJJDPDNH();

	[CompilerGenerated]
	private sealed class CKFKAFPOJMB : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public TypeTextComponent _003C_003E4__this;

		public string text;

		private int _003Clen_003E5__2;

		private float _003Cspeed_003E5__3;

		private Stack<string> _003CtagType_003E5__4;

		private int _003Ci_003E5__5;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				checked
				{
					_ = (int)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Unknown opcode: 0xFF*/;
				}
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				checked
				{
					_ = (int)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Unknown opcode: 0xFF*/;
				}
			}
		}

		[DebuggerHidden]
		public CKFKAFPOJMB(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			TypeTextComponent typeTextComponent = _003C_003E4__this;
			if (num != 0)
			{
				if (num != 1)
				{
					return false;
				}
				_003C_003E1__state = -1;
				goto IL_05fa;
			}
			_003C_003E1__state = -1;
			typeTextComponent.DBFJGAILANN = "";
			_003Clen_003E5__2 = this.text.Length;
			_003Cspeed_003E5__3 = typeTextComponent._defaultSpeed;
			_003CtagType_003E5__4 = new Stack<string>();
			_003Ci_003E5__5 = 0;
			goto IL_060c;
			IL_05fa:
			_003Ci_003E5__5++;
			goto IL_060c;
			IL_060c:
			if (_003Ci_003E5__5 < _003Clen_003E5__2)
			{
				if (this.text.get_Chars(_003Ci_003E5__5) == '[' && _003Ci_003E5__5 + 6 < _003Clen_003E5__2 && this.text.Substring(_003Ci_003E5__5, 7).Equals("[speed="))
				{
					string text = "";
					for (int i = _003Ci_003E5__5 + 7; i < _003Clen_003E5__2 && this.text.get_Chars(i) != ']'; i++)
					{
						text += this.text.get_Chars(i);
					}
					if (!float.TryParse(text, out _003Cspeed_003E5__3))
					{
						_003Cspeed_003E5__3 = 0.05f;
					}
					_003Ci_003E5__5 += 8 + text.Length - 1;
				}
				else if (this.text.get_Chars(_003Ci_003E5__5) == '[' && _003Ci_003E5__5 + 7 < _003Clen_003E5__2 && this.text.get_Chars(_003Ci_003E5__5 + 7) == ']')
				{
					typeTextComponent.DBFJGAILANN += this.text.Substring(_003Ci_003E5__5, 8);
					_003Ci_003E5__5 += 7;
				}
				else
				{
					bool flag = false;
					for (int j = 0; j < FFMJIEDGICI.Length; j++)
					{
						string text2 = $"<{FFMJIEDGICI[j]}>";
						if (this.text.get_Chars(_003Ci_003E5__5) == '<' && _003Ci_003E5__5 + (1 + FFMJIEDGICI[j].Length) < _003Clen_003E5__2 && this.text.Substring(_003Ci_003E5__5, 2 + FFMJIEDGICI[j].Length).Equals(text2))
						{
							typeTextComponent.DBFJGAILANN += text2;
							_003Ci_003E5__5 += 2 + FFMJIEDGICI[j].Length - 1;
							flag = true;
							_003CtagType_003E5__4.Push(FFMJIEDGICI[j]);
							break;
						}
					}
					if (this.text.get_Chars(_003Ci_003E5__5) == '<' && _003Ci_003E5__5 + 16 < _003Clen_003E5__2 && this.text.Substring(_003Ci_003E5__5, 8).Equals("<color=#") && this.text.get_Chars(_003Ci_003E5__5 + 16) == '>')
					{
						typeTextComponent.DBFJGAILANN += this.text.Substring(_003Ci_003E5__5, 16);
						_003Ci_003E5__5 += 15;
						flag = true;
						_003CtagType_003E5__4.Push("color");
					}
					if (this.text.get_Chars(_003Ci_003E5__5) == '<' && _003Ci_003E5__5 + 5 < _003Clen_003E5__2 && this.text.Substring(_003Ci_003E5__5, 6).Equals("<size="))
					{
						string text3 = "";
						float result = typeTextComponent.NKBLLIDEIHL.fontSize;
						for (int k = _003Ci_003E5__5 + 6; k < _003Clen_003E5__2 && this.text.get_Chars(k) != '>'; k++)
						{
							text3 += this.text.get_Chars(k);
						}
						if (float.TryParse(text3, out result))
						{
							typeTextComponent.DBFJGAILANN += this.text.Substring(_003Ci_003E5__5, 7 + text3.Length);
							_003Ci_003E5__5 += 7 + text3.Length - 1;
							flag = true;
							_003CtagType_003E5__4.Push("size");
						}
					}
					for (int l = 0; l < NOAKBAOBFCK.Length; l++)
					{
						string text4 = $"</{NOAKBAOBFCK[l]}>";
						if (this.text.get_Chars(_003Ci_003E5__5) == '<' && _003Ci_003E5__5 + (2 + NOAKBAOBFCK[l].Length) < _003Clen_003E5__2 && this.text.Substring(_003Ci_003E5__5, 3 + NOAKBAOBFCK[l].Length).Equals(text4))
						{
							typeTextComponent.DBFJGAILANN += text4;
							_003Ci_003E5__5 += 3 + NOAKBAOBFCK[l].Length - 1;
							flag = true;
							_003CtagType_003E5__4.Pop();
							break;
						}
					}
					if (!flag)
					{
						typeTextComponent.DBFJGAILANN += this.text.get_Chars(_003Ci_003E5__5);
						string text5 = "";
						foreach (string item in _003CtagType_003E5__4)
						{
							text5 += $"</{item}>";
						}
						typeTextComponent.NKBLLIDEIHL.text = typeTextComponent.DBFJGAILANN + text5 + "<size=" + typeTextComponent.MAHHCFFJLBG + ">  </size>";
						if (this.text.get_Chars(_003Ci_003E5__5) != '>')
						{
							_003C_003E2__current = new WaitForSeconds(_003Cspeed_003E5__3 - 0.01f);
							_003C_003E1__state = 1;
							return true;
						}
					}
				}
				goto IL_05fa;
			}
			typeTextComponent.MDAIMELDKOE = null;
			if (typeTextComponent.GKILFCNDDPN != null)
			{
				typeTextComponent.GKILFCNDDPN();
			}
			typeTextComponent.isFinished = true;
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[SerializeField]
	private float _defaultSpeed = 0.05f;

	private Text NKBLLIDEIHL;

	private string DBFJGAILANN;

	private string GNEABGCJKGJ;

	private Coroutine MDAIMELDKOE;

	private static readonly string[] FFMJIEDGICI = new string[2] { "b", "i" };

	private static readonly string[] NOAKBAOBFCK = new string[4] { "b", "i", "size", "color" };

	private DBFHJJDPDNH GKILFCNDDPN;

	private int MAHHCFFJLBG;

	public bool isFinished;

	public void MEGBENKDIPG(string EFAOABPGIJN, float GMLNMKJCLGK = -1f)
	{
		LPGHBBNLIFA();
		JJBHOIJMMJO(EFAOABPGIJN);
		_defaultSpeed = ((GMLNMKJCLGK > 0f) ? GMLNMKJCLGK : _defaultSpeed);
		GNEABGCJKGJ = JAABKCMGGHM(EFAOABPGIJN);
		NKBLLIDEIHL.text = "";
		if (MDAIMELDKOE != null)
		{
			StopCoroutine(MDAIMELDKOE);
		}
		MDAIMELDKOE = StartCoroutine(JGOFGBGIEGH(EFAOABPGIJN));
	}

	public int EDAIJGIOKJC()
	{
		return NKBLLIDEIHL.text.Length;
	}

	public void DJELJJKIDAO(DBFHJJDPDNH NBMEINEPCOJ)
	{
		GKILFCNDDPN = NBMEINEPCOJ;
	}

	private string JAABKCMGGHM(string EFAOABPGIJN)
	{
		string text = "";
		int length = EFAOABPGIJN.Length;
		for (int i = 0; i < length; i++)
		{
			if (EFAOABPGIJN.get_Chars(i) == '[' && i + 6 < length && EFAOABPGIJN.Substring(i, 7).Equals("[speed="))
			{
				int num = 0;
				for (int j = i + 7; j < length && EFAOABPGIJN.get_Chars(j) != ']'; j++)
				{
					num++;
				}
				i += 8 + num - 1;
			}
			else
			{
				text += EFAOABPGIJN.get_Chars(i);
			}
		}
		return text;
	}

	private void LPGHBBNLIFA()
	{
		if (NKBLLIDEIHL == null)
		{
			NKBLLIDEIHL = GetComponent<Text>();
		}
		isFinished = false;
	}

	public void PHKFMLONHPL()
	{
		if (MDAIMELDKOE != null)
		{
			StopCoroutine(MDAIMELDKOE);
		}
		MDAIMELDKOE = null;
		NKBLLIDEIHL.text = GNEABGCJKGJ;
		if (GKILFCNDDPN != null)
		{
			GKILFCNDDPN();
		}
	}

	private void JJBHOIJMMJO(string EFAOABPGIJN)
	{
		int num = NKBLLIDEIHL.fontSize;
		string pattern = "\\d+";
		foreach (Match item in new Regex("<size=\\d+>").Matches(EFAOABPGIJN))
		{
			foreach (Match item2 in new Regex(pattern).Matches(item.Value))
			{
				string value = item2.Value;
				int result = 0;
				int.TryParse(value, out result);
				if (result > num)
				{
					num = result;
				}
			}
		}
		MAHHCFFJLBG = num;
	}

	[IteratorStateMachine(typeof(CKFKAFPOJMB))]
	public IEnumerator JGOFGBGIEGH(string EFAOABPGIJN)
	{
		//yield-return decompiler failed: Could not find currentField
		return new CKFKAFPOJMB(0)
		{
			_003C_003E4__this = this,
			text = EFAOABPGIJN
		};
	}

	public bool CHNPMKAMKOE()
	{
		return MDAIMELDKOE != null;
	}

	public void Awake()
	{
		LPGHBBNLIFA();
	}
}
