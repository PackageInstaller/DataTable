using Lens.Framework.UI;

[BinderParams(typeof(LTMPInputField))]
public enum LTMPInputFieldBinderWrapAttributeType
{
	shouldHideMobileInput = 10003,
	text = 20005,
	caretBlinkRate = 30006,
	caretWidth = 40004,
	caretColor = 50007,
	customCaretColor = 60003,
	selectionColor = 70007,
	onEndEdit = 80104,
	onValueChanged = 90104,
	readOnly = 110003,
	characterLimit = 110004,
	asteriskChar = 120009,
	caretPosition = 130004,
	selectionAnchorPosition = 140004,
	selectionFocusPosition = 150004,
	interactable = 160003,
	enabled = 170003
}
