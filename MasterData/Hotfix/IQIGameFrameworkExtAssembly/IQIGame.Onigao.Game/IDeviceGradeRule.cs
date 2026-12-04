using IQIGame.Rendering;

namespace IQIGame.Onigao.Game;

public interface IDeviceGradeRule
{
	string Name { get; }

	GameRender.LODLevel? Evaluate(in DeviceProfile profile);
}
