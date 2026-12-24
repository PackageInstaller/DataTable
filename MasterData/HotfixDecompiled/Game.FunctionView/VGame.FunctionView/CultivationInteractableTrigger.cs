namespace VGame.FunctionView
{
	public class CultivationInteractableTrigger : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
	{
		[HideInInspector]
		public int index;

		public void OnPointerClick(PointerEventData eventData)
		{
			ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
			Scene clientScene = YIUIComponent.ClientScene;
			Evt_UI_CultivationSelectEditingCharacter evt_UI_CultivationSelectEditingCharacter = new Evt_UI_CultivationSelectEditingCharacter
			{
				CharacterPosition = index
			};
			TraceRt.ViewEnter((283228425));
			((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_UI_CultivationSelectEditingCharacter));
			TraceRt.ViewExit();
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NewbieGuideWaitEventNotify
			{
				Key = ZString.Concat((string)("clickCultivationModel"), (index))
			}));
		}
	}
}
