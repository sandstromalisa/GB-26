using System;
using System.Collections.Generic;
using UnityEngine;

public class ShapesandColours : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
class Animal
{
    // 'virtual'
    public virtual void Speak()
    {
        Debug.Log("gulp");
    }
}
class Dog : Animal
{
    public override void Speak() => Debug.Log("Dog says: Woof!");
}

class Cat : Animal
{
    public override void Speak() => Debug.Log("Cat says: Meow!");
}
class Program
{
    static void Main()
    {
        // Polymorfism
        List<Animal> animals = new List<Animal> { new Dog(), new Cat(), new Animal() };

        foreach (var animal in animals)
        {
            animal.Speak();
        }
    }
}