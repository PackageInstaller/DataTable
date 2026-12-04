namespace IQIGame.Onigao.Logic;

public interface ITargetSelect
{
	bool inputSelect { get; }

	ETargetSelectType selectType { get; }

	IUnit self { get; set; }

	void Select(SelectParam input, bool selectDead);

	void Initialize(IUnit unit, TargetSelectConfig selectConfig);
}
