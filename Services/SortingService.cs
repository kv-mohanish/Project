using EmployeeManagementSystem.Models;

namespace EmployeeManagementSystem.Services;

public class SortingService
{
    public void BubbleSort(Employee[] employees, int count)
    {
        for (int i = 0; i < count - 1; i++)
        {
            bool swapped = false;

            for (int j = 0; j < count - i - 1; j++)
            {
                if (employees[j].Salary < employees[j + 1].Salary)
                {
                    Swap(employees, j, j + 1);
                    swapped = true;
                }
            }

            if (!swapped)
            {
                break;
            }
        }
    }

    public void SelectionSort(Employee[] employees, int count)
    {
        for (int i = 0; i < count - 1; i++)
        {
            int highestIndex = i;

            for (int j = i + 1; j < count; j++)
            {
                if (employees[j].Salary > employees[highestIndex].Salary)
                {
                    highestIndex = j;
                }
            }

            if (highestIndex != i)
            {
                Swap(employees, i, highestIndex);
            }
        }
    }

    public void QuickSort(Employee[] employees, int low, int high)
    {
        if (low < high)
        {
            int partitionIndex = Partition(employees, low, high);
            QuickSort(employees, low, partitionIndex - 1);
            QuickSort(employees, partitionIndex + 1, high);
        }
    }

    public Employee[] CopyEmployees(Employee[] employees, int count)
    {
        Employee[] copy = new Employee[count];

        for (int i = 0; i < count; i++)
        {
            copy[i] = employees[i];
        }

        return copy;
    }

    private int Partition(Employee[] employees, int low, int high)
    {
        decimal pivot = employees[high].Salary;
        int smallerIndex = low - 1;

        for (int currentIndex = low; currentIndex < high; currentIndex++)
        {
            if (employees[currentIndex].Salary >= pivot)
            {
                smallerIndex++;
                Swap(employees, smallerIndex, currentIndex);
            }
        }

        Swap(employees, smallerIndex + 1, high);
        return smallerIndex + 1;
    }

    private void Swap(Employee[] employees, int firstIndex, int secondIndex)
    {
        Employee temporary = employees[firstIndex];
        employees[firstIndex] = employees[secondIndex];
        employees[secondIndex] = temporary;
    }
}
