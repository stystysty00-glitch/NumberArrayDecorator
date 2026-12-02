namespace NumberArrayDecoratorLib
{
    /// <summary>
    /// Інтерфейс компонента (Component): визначає спільні операції для класу «Масив чисел» та його декораторів.
    /// </summary>
    public interface INumberArray
    {
        double[] GetNumbers();
        string FormatContent();
        string Display();
    }
}
