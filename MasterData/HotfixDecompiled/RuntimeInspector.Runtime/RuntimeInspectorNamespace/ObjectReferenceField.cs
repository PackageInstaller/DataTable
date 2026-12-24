namespace RuntimeInspectorNamespace
{
	public class ObjectReferenceField : InspectorField, IDropHandler, IEventSystemHandler
	{
		[SerializeField]
		private RectTransform referencePickerArea;

		[SerializeField]
		private PointerEventListener input;

		[SerializeField]
		private PointerEventListener inspectReferenceButton;

		private Image inspectReferenceImage;

		[SerializeField]
		protected Image background;

		[SerializeField]
		protected Text referenceNameText;

		public override void Initialize()
		{
			base.Initialize();
			input.PointerClick += ShowReferencePicker;
			if (inspectReferenceButton != null)
			{
				inspectReferenceButton.PointerClick += InspectReference;
				inspectReferenceImage = inspectReferenceButton.GetComponent<Image>();
			}
		}

		public override bool SupportsType(Type type)
		{
			return typeof(UnityEngine.Object).IsAssignableFrom(type);
		}

		private void ShowReferencePicker(PointerEventData eventData)
		{
			UnityEngine.Object[] array = Resources.FindObjectsOfTypeAll(BoundVariableType);
			ObjectReferencePicker.Instance.Skin = Inspector.Skin;
			ObjectReferencePicker instance = ObjectReferencePicker.Instance;
			ObjectReferencePicker.ReferenceCallback onReferenceChanged = (object reference) =>
			{
				OnReferenceChanged((UnityEngine.Object)reference);
			};
			ObjectReferencePicker.NameGetter referenceNameGetter = (object reference) => (!(UnityEngine.Object)reference) ? "None" : ((UnityEngine.Object)reference).name;
			ObjectReferencePicker.NameGetter referenceDisplayNameGetter = (object reference) => reference.GetNameWithType();
			object[] references = array;
			instance.Show(onReferenceChanged, null, referenceNameGetter, referenceDisplayNameGetter, references, (UnityEngine.Object)Value, includeNullReference: true, "Select " + BoundVariableType.Name, Inspector.Canvas);
		}

		private void InspectReference(PointerEventData eventData)
		{
			if (Value != null && !Value.Equals(null))
			{
				if (Value is UnityEngine.Component)
				{
					Inspector.InspectInternal(((UnityEngine.Component)Value).gameObject);
				}
				else
				{
					Inspector.InspectInternal(Value);
				}
			}
		}

		protected override void OnBound(MemberInfo variable)
		{
			base.OnBound(variable);
			OnReferenceChanged((UnityEngine.Object)Value);
		}

		protected virtual void OnReferenceChanged(UnityEngine.Object reference)
		{
			if ((UnityEngine.Object)Value != reference)
			{
				Value = reference;
			}
			if (referenceNameText != null)
			{
				referenceNameText.text = reference.GetNameWithType(BoundVariableType);
			}
			if (inspectReferenceButton != null)
			{
				inspectReferenceButton.gameObject.SetActive(Value != null && !Value.Equals(null));
			}
			Inspector.RefreshDelayed();
		}

		public void OnDrop(PointerEventData eventData)
		{
			UnityEngine.Object obj = (UnityEngine.Object)RuntimeInspectorUtils.GetAssignableObjectFromDraggedReferenceItem(eventData, BoundVariableType);
			if ((bool)obj)
			{
				OnReferenceChanged(obj);
			}
		}

		protected override void OnSkinChanged()
		{
			base.OnSkinChanged();
			background.color = Skin.InputFieldNormalBackgroundColor.Tint(0.075f);
			referenceNameText.SetSkinInputFieldText(Skin);
			referenceNameText.resizeTextMinSize = Mathf.Max(2, Skin.FontSize - 2);
			referenceNameText.resizeTextMaxSize = Skin.FontSize;
			if ((bool)inspectReferenceImage)
			{
				inspectReferenceImage.color = Skin.TextColor.Tint(0.1f);
				inspectReferenceImage.GetComponent<LayoutElement>().SetWidth(Mathf.Max(Skin.LineHeight - 8, 6));
			}
			if ((bool)referencePickerArea)
			{
				Vector2 anchorMin = new Vector2(Skin.LabelWidthPercentage, 0f);
				variableNameMask.rectTransform.anchorMin = anchorMin;
				referencePickerArea.anchorMin = anchorMin;
			}
		}

		public override void Refresh()
		{
			object value = Value;
			base.Refresh();
			if (value != Value)
			{
				OnReferenceChanged((UnityEngine.Object)Value);
			}
		}
	}
}
