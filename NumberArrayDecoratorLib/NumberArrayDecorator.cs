using System;

namespace NumberArrayDecoratorLib
{
    /// <summary>
    /// Базовий абстрактний декоратор (Decorator):
    /// реалізує INumberArray та зберігає посилання на обгорнутий об'єкт INumberArray.
    /// </summary>
    public abstract class NumberArrayDecorator : INumberArray
    {
        protected readonly INumberArray wrappedComponent;

        protected NumberArrayDecorator(INumberArray component)
        {
            wrappedComponent = component ?? throw new ArgumentNullException(nameof(component));
        }

        public virtual double[] GetNumbers()
        {
            return wrappedComponent.GetNumbers();
        }

        public virtual string FormatContent()
        {
            return wrappedComponent.FormatContent();
        }

        public virtual string Display()
        {
            return wrappedComponent.Display();
        }
    }
}
