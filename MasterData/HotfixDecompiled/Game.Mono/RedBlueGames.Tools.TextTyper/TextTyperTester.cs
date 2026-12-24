namespace RedBlueGames.Tools.TextTyper
{
	public class TextTyperTester : MonoBehaviour
	{
		[SerializeField]
		private AudioClip printSoundEffect;

		[Header("UI References")]
		[SerializeField]
		private Button printNextButton;

		[SerializeField]
		private Button printNoSkipButton;

		[SerializeField]
		private Toggle pauseGameToggle;

		private Queue<string> dialogueLines = new Queue<string>();

		[SerializeField]
		[Tooltip("The text typer element to test typing with")]
		private TextTyper testTextTyper;

		public void Start()
		{
			TextTyper textTyper = testTextTyper;
			textTyper.PrintCompleted = (Action)Delegate.Combine(textTyper.PrintCompleted, new Action(HandlePrintCompleted));
			TextTyper textTyper2 = testTextTyper;
			textTyper2.CharacterPrinted = (Action<string>)Delegate.Combine(textTyper2.CharacterPrinted, new Action<string>(HandleCharacterPrinted));
			((UnityEngine.Events.UnityEvent)(((Button)(printNextButton)).onClick)).AddListener((UnityAction)(new UnityAction(HandlePrintNextClicked)));
			((UnityEngine.Events.UnityEvent)(((Button)(printNoSkipButton)).onClick)).AddListener((UnityAction)(new UnityAction(HandlePrintNoSkipClicked)));
			dialogueLines.Enqueue("Hello! My name is... <delay=0.5>NPC</delay>. Got it, <i>bub</i>?");
			dialogueLines.Enqueue("You can <b>use</b> <i>uGUI</i> <size=40>text</size> <size=20>tag</size> and <color=#ff0000ff>color</color> tag <color=#00ff00ff>like this</color>.");
			dialogueLines.Enqueue("bold <b>text</b> test <b>bold</b> text <b>test</b>");
			dialogueLines.Enqueue("Sprites!<sprite index=0><sprite index=1><sprite index=2><sprite index=3>Isn't that neat?");
			dialogueLines.Enqueue("You can <size=40>size 40</size> and <size=20>size 20</size>");
			dialogueLines.Enqueue("You can <color=#ff0000ff>color</color> tag <color=#00ff00ff>like this</color>.");
			dialogueLines.Enqueue("Sample Shake Animations: <anim=lightrot>Light Rotation</anim>, <anim=lightpos>Light Position</anim>, <anim=fullshake>Full Shake</anim>\nSample Curve Animations: <animation=slowsine>Slow Sine</animation>, <animation=bounce>Bounce Bounce</animation>, <animation=crazyflip>Crazy Flip</animation>");
			((TextTyperTester)(this)).ShowScript();
		}

		public void Update()
		{
			float num2 = default;
						goto __obf_state_16_default;
			__obf_state_16_0:
				{
					RichTextTag richTextTag = RichTextTag.ParseNext((string)("blah<color=red>boo</color"));
					((TextTyperTester)(this)).LogTag((RichTextTag)(richTextTag));
					richTextTag = RichTextTag.ParseNext((string)("<color=blue>blue</color"));
					((TextTyperTester)(this)).LogTag((RichTextTag)(richTextTag));
					richTextTag = RichTextTag.ParseNext((string)("No tag in here"));
					((TextTyperTester)(this)).LogTag((RichTextTag)(richTextTag));
					richTextTag = RichTextTag.ParseNext((string)("No <color=blueblue</color tag here either"));
					((TextTyperTester)(this)).LogTag((RichTextTag)(richTextTag));
					richTextTag = RichTextTag.ParseNext((string)("This tag is a closing tag </bold>"));
					((TextTyperTester)(this)).LogTag((RichTextTag)(richTextTag));
					return;
				}
			__obf_state_16_default:
				num2 = (((Toggle)(pauseGameToggle)).isOn ? 1913848805 : 1908845755);
				goto __obf_state_16_2;
			__obf_state_16_2:
				Time.timeScale = (num2);
				if (((ButtonControl)(((Keyboard)(Keyboard.current)).spaceKey)).isPressed)
				{
					goto __obf_state_16_0;
				}
				return;


		}

		private void HandlePrintNextClicked()
		{
						goto __obf_state_17_default;
			__obf_state_17_default:
				if (((TextTyper)(testTextTyper)).IsSkippable())
				{
					goto __obf_state_17_1;
				}
				goto IL_0032;
			__obf_state_17_3:
				((TextTyper)(testTextTyper)).Skip();
				return;
			__obf_state_17_1:
				if (((TextTyper)(testTextTyper)).IsTyping)
				{
					goto __obf_state_17_3;
				}
				goto IL_0032;
			__obf_state_17_0:
				{
					((TextTyperTester)(this)).ShowScript();
					return;
				}
			IL_0032:
				goto __obf_state_17_0;


		}

		private void HandlePrintNoSkipClicked()
		{
			((TextTyperTester)(this)).ShowScript();
		}

		private void ShowScript()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (dialogueLines.Count <= 0)
					{
						return;
					}
					break;
				case 0:
					((TextTyper)(testTextTyper)).TypeText((string)(dialogueLines.Dequeue()), (943836882), (ET.Scene)(null));
					return;
				}
				num = 0;
			}
		}

		private void LogTag(RichTextTag tag)
		{
			if (tag != null)
			{
				switch (0)
				{
				}
				UnityEngine.Debug.Log(("Tag: " + tag.ToString()));
			}
		}

		private void HandleCharacterPrinted(string printedCharacter)
		{
			AudioSource audioSource = default;
						goto __obf_state_18_default;
			__obf_state_18_2:
				audioSource = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).AddComponent<AudioSource>();
				goto IL_0076;
			__obf_state_18_1:
				audioSource = ((UnityEngine.Component)(this)).GetComponent<AudioSource>();
				if ((UnityEngine.Object)(audioSource) == (UnityEngine.Object)(null))
				{
					goto __obf_state_18_2;
				}
				goto IL_0076;
			__obf_state_18_4:
				if (printedCharacter == "\n")
				{
					return;
				}
				goto __obf_state_18_1;
			__obf_state_18_default:
				if (printedCharacter == " ")
				{
					return;
				}
				goto __obf_state_18_4;
			__obf_state_18_0:
				{
					((AudioSource)(audioSource)).clip = (AudioClip)(printSoundEffect);
					((AudioSource)(audioSource)).Play();
					return;
				}
			IL_0076:
				goto __obf_state_18_0;


		}

		private void HandlePrintCompleted()
		{
			UnityEngine.Debug.Log(("TypeText Complete"));
		}
	}
}
