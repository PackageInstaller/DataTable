using Framework.Helper;
using Framework.Signal;
using GameLogic;
using Naninovel;
using Naninovel.Commands;

[CommandAlias("char")]
public class cuChar : ModifyCharacter
{
	public StringParameter emo;

	public DecimalParameter emoCross = 0.5f;

	public StringParameter emo2;

	public DecimalParameter emo2Cross = 0.5f;

	public StringParameter anims;

	public override async UniTask ExecuteAsync(AsyncToken asyncToken = default(AsyncToken))
	{
		await base.ExecuteAsync(asyncToken);
		if (asyncToken.Canceled || !(AssignedId != "*") || !(ActorManager.GetActor(AssignedId) is GenericCharacter genericCharacter) || !(genericCharacter.GameObject != null))
		{
			return;
		}
		if (emo.HasValue && !string.IsNullOrEmpty(emo.Value))
		{
			string text = emo.Value;
			bool in_loop = true;
			if (text.Contains("#"))
			{
				string[] array = text.Split('#');
				if (array.Length == 2)
				{
					text = array[0];
					in_loop = array[1] != "0";
				}
			}
			Singleton<SignalManager>.Get().Find<Signal_Scenario__changeCharacterAnimation>()?.Invoke(AssignedId, text, in_loop, emoCross);
		}
		if (emo2.HasValue && !string.IsNullOrEmpty(emo2.Value))
		{
			string text2 = emo2.Value;
			bool in_loop2 = false;
			if (text2.Contains("#"))
			{
				string[] array2 = text2.Split('#');
				if (array2.Length == 2)
				{
					text2 = array2[0];
					in_loop2 = array2[1] != "0";
				}
			}
			Singleton<SignalManager>.Get().Find<Signal_Scenario__changeCharacterEmotion>()?.Invoke(AssignedId, text2, in_loop2, emo2Cross);
		}
		if (anims.HasValue && !string.IsNullOrEmpty(anims.Value))
		{
			Singleton<SignalManager>.Get().Find<Signal_Scenario__queueCharacterAnimation>()?.Invoke(AssignedId, anims);
		}
	}
}
